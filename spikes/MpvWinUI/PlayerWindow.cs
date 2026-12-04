using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DXGI;
using Windows.Graphics;

namespace MpvWinUI;

/// <summary>
/// Spike: libmpv renders through the D3D11 render API into a texture of a composition swap chain shown by a
/// SwapChainPanel, with a XAML overlay on top. Usage: MpvWinUI.exe &lt;video&gt; [result.json] [seconds]
/// The run is scripted: it plays, resizes the window twice, saves a screenshot and writes timings, then exits.
/// </summary>
public sealed unsafe class PlayerWindow : Window
{
    private static PlayerWindow? s_current;

    private readonly string _file;
    private readonly string? _resultPath;
    private readonly int _seconds;
    private readonly SwapChainPanel _panel = new();
    private readonly TextBlock _stats = new() { Foreground = new SolidColorBrush(Colors.White), FontSize = 14 };
    private readonly AutoResetEvent _wake = new(false);
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    // Offset from process start to this window's clock, so times can be reported from process start.
    private readonly double _msProcessToClock = (DateTime.Now - Process.GetCurrentProcess().StartTime).TotalMilliseconds;
    private readonly List<string> _log = [];

    private ID3D11Device? _device;
    private IDXGISwapChain1? _swapChain;
    private nint _mpv, _render;
    private Thread? _renderThread, _eventThread;
    private volatile bool _quit;
    private volatile int _resizeW, _resizeH;
    private volatile bool _resizePending;

    private double _msLoaded, _msLoadfile = -1, _msFileLoaded = -1, _msFirstFrame = -1;
    private int _presented, _renderErrors;
    private readonly List<(double t, int frames)> _samples = [];
    private DispatcherTimer? _timer;
    private int _step;

    public PlayerWindow(string[] args)
    {
        s_current = this;
        _file = args.Length > 0 ? Path.GetFullPath(args[0]) : throw new ArgumentException("usage: MpvWinUI <video> [result.json] [seconds]");
        _resultPath = args.Length > 1 ? args[1] : null;
        _seconds = args.Length > 2 ? int.Parse(args[2]) : 10;

        Title = "Reel spike: libmpv D3D11 in WinUI 3";
        var grid = new Grid { Background = new SolidColorBrush(Colors.Black) };
        grid.Children.Add(_panel);
        grid.Children.Add(new Border
        {
            Background = new SolidColorBrush(Windows.UI.Color.FromArgb(170, 0, 0, 0)),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(12),
            Margin = new Thickness(16),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
            Child = _stats,
        });
        grid.Children.Add(new Button
        {
            Content = "XAML button over video",
            Margin = new Thickness(16),
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Bottom,
        });
        Content = grid;
        AppWindow.Resize(new SizeInt32(1280, 720));
        _panel.Loaded += OnPanelLoaded;
        _panel.SizeChanged += (_, _) => QueueResize();
        Closed += (_, _) => Shutdown();
    }

    private double Ms => _clock.Elapsed.TotalMilliseconds;

    private void Log(string s)
    {
        lock (_log) _log.Add($"{Ms,8:F1} ms  {s}");
    }

    private (int w, int h) PanelPixels() =>
        (Math.Max(1, (int)(_panel.ActualWidth * _panel.CompositionScaleX)),
         Math.Max(1, (int)(_panel.ActualHeight * _panel.CompositionScaleY)));

    private void OnPanelLoaded(object sender, RoutedEventArgs e)
    {
        _msLoaded = Ms;
        try
        {
            CreateDevice();
            StartMpv();
        }
        catch (Exception ex)
        {
            Log("FAILED: " + ex);
            _stats.Text = ex.Message;
            WriteResult();
            return;
        }
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        _timer.Tick += OnTick;
        _timer.Start();
    }

    private void CreateDevice()
    {
        // VideoSupport is needed for d3d11va decoding on this device; no SINGLETHREADED (see render_d3d11.h).
        // REEL_ADAPTER=<index> picks a GPU (0 = the system default); used to compare GPUs on hybrid laptops.
        IDXGIAdapter1? chosen = null;
        if (int.TryParse(Environment.GetEnvironmentVariable("REEL_ADAPTER"), out var index))
        {
            using var f = DXGI.CreateDXGIFactory1<IDXGIFactory1>();
            f.EnumAdapters1((uint)index, out chosen).CheckError();
        }
        D3D11.D3D11CreateDevice(chosen, chosen is null ? DriverType.Hardware : DriverType.Unknown,
            DeviceCreationFlags.BgraSupport | DeviceCreationFlags.VideoSupport,
            [FeatureLevel.Level_11_1, FeatureLevel.Level_11_0], out _device).CheckError();
        chosen?.Dispose();

        using var dxgiDevice = _device!.QueryInterface<IDXGIDevice>();
        dxgiDevice.GetAdapter(out var adapter).CheckError();
        using (adapter)
        {
            Log($"D3D11 device on: {adapter.Description.Description}");
            using var factory = adapter.GetParent<IDXGIFactory2>();
            var (w, h) = PanelPixels();
            var desc = new SwapChainDescription1
            {
                Width = (uint)w, Height = (uint)h,
                Format = Format.B8G8R8A8_UNorm,
                SampleDescription = new SampleDescription(1, 0),
                BufferUsage = Usage.RenderTargetOutput,
                BufferCount = 2,
                SwapEffect = SwapEffect.FlipSequential,
                Scaling = Scaling.Stretch,
                AlphaMode = Vortice.DXGI.AlphaMode.Ignore,
            };
            _swapChain = factory.CreateSwapChainForComposition(_device, desc);
            Log($"swap chain {w}x{h}");
        }
        SetSwapChain(_panel, _swapChain.NativePointer);
    }

    /// <summary>ISwapChainPanelNative::SetSwapChain (microsoft.ui.xaml.media.dxinterop.h), called by vtable slot.</summary>
    private static void SetSwapChain(SwapChainPanel panel, nint swapChain)
    {
        var unknown = ((WinRT.IWinRTObject)panel).NativeObject.ThisPtr;
        var iid = new Guid("63aad0b8-7c24-40ff-85a8-640d944cc325");
        Marshal.ThrowExceptionForHR(Marshal.QueryInterface(unknown, in iid, out var native));
        try
        {
            var setSwapChain = (delegate* unmanaged[Stdcall]<nint, nint, int>)(*(nint**)native)[3];
            Marshal.ThrowExceptionForHR(setSwapChain(native, swapChain));
        }
        finally { Marshal.Release(native); }
    }

    private void StartMpv()
    {
        var t0 = Ms;
        _mpv = Mpv.Create();
        Log($"mpv_create took {Ms - t0:F0} ms (includes loading libmpv-2.dll)");
        if (_mpv == 0) throw new InvalidOperationException("mpv_create failed");
        Mpv.SetOptionString(_mpv, "vo", "libmpv");
        Mpv.SetOptionString(_mpv, "hwdec", "d3d11va");
        // Only the D3D11 interop: probing the others (dxva2-dxgi, ANGLE/EGL) cost 0.7 s in the first runs.
        Mpv.SetOptionString(_mpv, "gpu-hwdec-interop", "d3d11va");
        // Persist compiled shaders; without a cache folder libplacebo recompiles them on every start.
        var cacheDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ReelSpike", "shader-cache");
        Directory.CreateDirectory(cacheDir);
        Mpv.SetOptionString(_mpv, "gpu-shader-cache", "yes");
        Mpv.SetOptionString(_mpv, "gpu-shader-cache-dir", cacheDir);
        // The render API cannot see the monitor; mpv otherwise estimates the refresh rate from our presents.
        var hz = DisplayRefreshRate();
        if (hz > 0) Mpv.SetOptionString(_mpv, "display-fps-override", hz.ToString());
        Log($"display refresh rate: {hz} Hz");
        Mpv.SetOptionString(_mpv, "terminal", "no");
        // REEL_PROFILE=fast tries mpv's cheaper rendering profile (bilinear scaling, no peak detection, no dithering).
        if (Environment.GetEnvironmentVariable("REEL_PROFILE") is { Length: > 0 } profile)
            Mpv.SetOptionString(_mpv, "profile", profile);
        Mpv.SetOptionString(_mpv, "keep-open", "yes");
        Mpv.SetOptionString(_mpv, "loop-file", "inf");
        if (_resultPath != null) Mpv.SetOptionString(_mpv, "log-file", Path.ChangeExtension(_resultPath, ".mpv.log"));
        t0 = Ms;
        Mpv.Check(Mpv.Initialize(_mpv), "mpv_initialize");
        Log($"mpv_initialize took {Ms - t0:F0} ms");

        var apiType = Marshal.StringToCoTaskMemUTF8("d3d11");
        var init = stackalloc nint[1];
        init[0] = _device!.NativePointer;
        var ps = stackalloc Mpv.RenderParam[3];
        ps[0] = new() { Type = Mpv.RenderParamApiType, Data = apiType };
        ps[1] = new() { Type = Mpv.RenderParamD3D11InitParams, Data = (nint)init };
        ps[2] = new() { Type = Mpv.RenderParamInvalid, Data = 0 };
        try { Mpv.Check(Mpv.RenderContextCreate(out _render, _mpv, ps), "mpv_render_context_create(d3d11)"); }
        finally { Marshal.FreeCoTaskMem(apiType); }
        Mpv.RenderContextSetUpdateCallback(_render, &OnMpvUpdate, 0);
        Log("render context created (d3d11)");

        _renderThread = new Thread(RenderLoop) { IsBackground = true, Name = "mpv render" };
        _renderThread.Start();
        _eventThread = new Thread(EventLoop) { IsBackground = true, Name = "mpv events" };
        _eventThread.Start();

        _msLoadfile = Ms;
        Mpv.Check(Mpv.Command(_mpv, "loadfile", _file), "loadfile");
        Log("loadfile " + _file);
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnMpvUpdate(nint _) => s_current?._wake.Set();

    private void QueueResize()
    {
        var (w, h) = PanelPixels();
        _resizeW = w; _resizeH = h; _resizePending = true;
        _wake.Set();
    }

    private void RenderLoop()
    {
        var fboTex = stackalloc nint[1];
        var ps = stackalloc Mpv.RenderParam[2];
        while (!_quit)
        {
            _wake.WaitOne(50);
            if (_quit) break;
            bool force = false;
            if (_resizePending && _swapChain != null)
            {
                _resizePending = false;
                var r = _swapChain.ResizeBuffers(2, (uint)_resizeW, (uint)_resizeH, Format.B8G8R8A8_UNorm, SwapChainFlags.None);
                Log($"resize buffers {_resizeW}x{_resizeH}: {(r.Success ? "ok" : r.ToString())}");
                force = true;
            }
            var flags = Mpv.RenderContextUpdate(_render);
            if ((flags & Mpv.RenderUpdateFrame) == 0 && !force) continue;

            using var backBuffer = _swapChain!.GetBuffer<ID3D11Texture2D>(0);
            fboTex[0] = backBuffer.NativePointer;
            ps[0] = new() { Type = Mpv.RenderParamD3D11Fbo, Data = (nint)fboTex };
            ps[1] = new() { Type = Mpv.RenderParamInvalid, Data = 0 };
            int rc = Mpv.RenderContextRender(_render, ps);
            if (rc < 0) { _renderErrors++; Log("render error: " + Mpv.Error(rc)); continue; }
            _swapChain.Present(1, PresentFlags.None);
            Mpv.RenderContextReportSwap(_render);
            Interlocked.Increment(ref _presented);
            // The first present that mpv asked for (not one forced by a resize) is the first video frame.
            if (!force && _msFirstFrame < 0) { _msFirstFrame = Ms; Log("first video frame presented"); }
        }
    }

    private void EventLoop()
    {
        while (!_quit)
        {
            var ev = Mpv.WaitEvent(_mpv, 0.25);
            if (ev == 0) continue;
            int id = Marshal.ReadInt32(ev);
            switch (id)
            {
                case Mpv.EventFileLoaded: _msFileLoaded = Ms; Log("file loaded"); break;
                case Mpv.EventVideoReconfig: Log("video reconfig"); break;
                case Mpv.EventPlaybackRestart: Log("playback restart"); break;
                case Mpv.EventEndFile: Log("end file"); break;
                case Mpv.EventShutdown: return;
            }
        }
    }

    private void OnTick(object? sender, object e)
    {
        _step++;
        double t = _step * 0.25;
        _samples.Add((Ms, _presented));
        _stats.Text =
            $"first frame: {(_msFirstFrame < 0 ? "…" : $"{_msFirstFrame - _msLoadfile:F0} ms after loadfile")}\n" +
            $"frames presented: {_presented}\n" +
            $"hwdec: {Mpv.GetString(_mpv, "hwdec-current") ?? "?"}  drops: {Mpv.GetString(_mpv, "frame-drop-count") ?? "?"}";

        if (t == 3.0) SaveScreenshot("1280x720");
        if (t == 4.0) AppWindow.Resize(new SizeInt32(1600, 900));
        if (t == 5.5) SaveScreenshot("1600x900");
        if (t == 6.0) AppWindow.Resize(new SizeInt32(960, 540));
        if (t == 7.5) SaveScreenshot("960x540");
        if (t >= _seconds)
        {
            _timer!.Stop();
            WriteResult();
            Close();
        }
    }

    private void SaveScreenshot(string tag)
    {
        if (_resultPath == null) return;
        var size = AppWindow.Size;
        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
        using var bmp = new System.Drawing.Bitmap(size.Width, size.Height);
        using (var g = System.Drawing.Graphics.FromImage(bmp))
        {
            var hdc = g.GetHdc();
            try { PrintWindow(hwnd, hdc, 2 /* PW_RENDERFULLCONTENT */); } finally { g.ReleaseHdc(hdc); }
        }
        var path = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(_resultPath))!, $"shot-{tag}.png");
        bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
        Log("screenshot " + path);
    }

    [DllImport("user32.dll")]
    private static extern bool PrintWindow(nint hwnd, nint hdc, uint flags);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool EnumDisplaySettingsW(string? device, int mode, byte* devMode);

    /// <summary>Refresh rate of the primary display (DEVMODEW.dmDisplayFrequency, offset 184).</summary>
    private static int DisplayRefreshRate()
    {
        var devMode = stackalloc byte[220];
        new Span<byte>(devMode, 220).Clear();
        *(ushort*)(devMode + 68) = 220; // dmSize
        return EnumDisplaySettingsW(null, -1 /* ENUM_CURRENT_SETTINGS */, devMode) ? *(int*)(devMode + 184) : 0;
    }

    private void WriteResult()
    {
        if (_resultPath == null) return;
        // Frame rate over the steady part of the run (from 1 s after the first frame to the end).
        double fps = 0;
        if (_msFirstFrame > 0 && _samples.Count > 2)
        {
            var steady = _samples.Where(s => s.t > _msFirstFrame + 1000).ToList();
            if (steady.Count > 2)
                fps = (steady[^1].frames - steady[0].frames) / ((steady[^1].t - steady[0].t) / 1000.0);
        }
        string? P(string n) => _mpv == 0 ? null : Mpv.GetString(_mpv, n);
        var result = new Dictionary<string, object?>
        {
            ["file"] = _file,
            ["ms_process_start_to_window_ready"] = _msProcessToClock + _msLoaded,
            ["ms_loadfile"] = _msLoadfile,
            ["ms_file_loaded"] = _msFileLoaded,
            ["ms_first_frame"] = _msFirstFrame,
            ["ms_loadfile_to_first_frame"] = _msFirstFrame < 0 ? null : _msFirstFrame - _msLoadfile,
            ["ms_process_start_to_first_frame"] = _msFirstFrame < 0 ? null : _msProcessToClock + _msFirstFrame,
            ["frames_presented"] = _presented,
            ["steady_presents_per_second"] = Math.Round(fps, 1),
            ["render_errors"] = _renderErrors,
            ["hwdec_current"] = P("hwdec-current"),
            ["frame_drop_count"] = P("frame-drop-count"),
            ["decoder_frame_drop_count"] = P("decoder-frame-drop-count"),
            ["vo_delayed_frame_count"] = P("vo-delayed-frame-count"),
            ["container_fps"] = P("container-fps"),
            ["video_params"] = P("video-params/pixelformat") + " " + P("video-params/w") + "x" + P("video-params/h")
                + " " + P("video-params/primaries") + " " + P("video-params/gamma"),
            ["video_out_params"] = P("video-out-params/pixelformat") + " " + P("video-out-params/gamma"),
            ["mpv_version"] = P("mpv-version"),
            ["log"] = _log.ToArray(),
        };
        File.WriteAllText(_resultPath, JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }));
    }

    private void Shutdown()
    {
        _quit = true;
        _wake.Set();
        _renderThread?.Join(2000);
        if (_render != 0) { Mpv.RenderContextFree(_render); _render = 0; }
        if (_mpv != 0) { Mpv.TerminateDestroy(_mpv); }
        _eventThread?.Join(2000);
        _mpv = 0;
        _swapChain?.Dispose();
        _device?.Dispose();
    }
}
