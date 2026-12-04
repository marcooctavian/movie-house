using System.Runtime.InteropServices;

namespace MpvWinUI;

/// <summary>Minimal libmpv client + render API bindings (client.h, render.h, render_d3d11.h).</summary>
internal static unsafe partial class Mpv
{
    private const string Lib = "libmpv-2.dll";

    public const int RenderParamInvalid = 0;
    public const int RenderParamApiType = 1;
    public const int RenderParamD3D11InitParams = 21;
    public const int RenderParamD3D11Fbo = 22;
    public const ulong RenderUpdateFrame = 1;

    public const int EventShutdown = 1, EventEndFile = 7, EventFileLoaded = 8, EventVideoReconfig = 17,
        EventPlaybackRestart = 21;

    [StructLayout(LayoutKind.Sequential)]
    public struct RenderParam { public int Type; public nint Data; }

    [LibraryImport(Lib, EntryPoint = "mpv_create")] public static partial nint Create();
    [LibraryImport(Lib, EntryPoint = "mpv_initialize")] public static partial int Initialize(nint ctx);
    [LibraryImport(Lib, EntryPoint = "mpv_terminate_destroy")] public static partial void TerminateDestroy(nint ctx);
    [LibraryImport(Lib, EntryPoint = "mpv_set_option_string", StringMarshalling = StringMarshalling.Utf8)]
    public static partial int SetOptionString(nint ctx, string name, string value);
    [LibraryImport(Lib, EntryPoint = "mpv_command")] public static partial int Command(nint ctx, nint* args);
    [LibraryImport(Lib, EntryPoint = "mpv_wait_event")] public static partial nint WaitEvent(nint ctx, double timeout);
    [LibraryImport(Lib, EntryPoint = "mpv_get_property_string", StringMarshalling = StringMarshalling.Utf8)]
    public static partial nint GetPropertyString(nint ctx, string name);
    [LibraryImport(Lib, EntryPoint = "mpv_free")] public static partial void Free(nint data);
    [LibraryImport(Lib, EntryPoint = "mpv_error_string")] public static partial nint ErrorString(int error);

    [LibraryImport(Lib, EntryPoint = "mpv_render_context_create")]
    public static partial int RenderContextCreate(out nint res, nint mpv, RenderParam* parameters);
    [LibraryImport(Lib, EntryPoint = "mpv_render_context_set_update_callback")]
    public static partial void RenderContextSetUpdateCallback(nint ctx, delegate* unmanaged[Cdecl]<nint, void> cb, nint data);
    [LibraryImport(Lib, EntryPoint = "mpv_render_context_update")] public static partial ulong RenderContextUpdate(nint ctx);
    [LibraryImport(Lib, EntryPoint = "mpv_render_context_render")]
    public static partial int RenderContextRender(nint ctx, RenderParam* parameters);
    [LibraryImport(Lib, EntryPoint = "mpv_render_context_report_swap")] public static partial void RenderContextReportSwap(nint ctx);
    [LibraryImport(Lib, EntryPoint = "mpv_render_context_free")] public static partial void RenderContextFree(nint ctx);

    public static string Error(int code) => Marshal.PtrToStringUTF8(ErrorString(code)) ?? code.ToString();

    public static void Check(int code, string what)
    {
        if (code < 0) throw new InvalidOperationException($"{what} failed: {Error(code)}");
    }

    public static string? GetString(nint ctx, string name)
    {
        var p = GetPropertyString(ctx, name);
        if (p == 0) return null;
        try { return Marshal.PtrToStringUTF8(p); } finally { Free(p); }
    }

    /// <summary>mpv_command with a NULL-terminated array of UTF-8 strings.</summary>
    public static int Command(nint ctx, params string[] args)
    {
        var ptrs = new nint[args.Length + 1];
        try
        {
            for (int i = 0; i < args.Length; i++) ptrs[i] = Marshal.StringToCoTaskMemUTF8(args[i]);
            fixed (nint* p = ptrs) return Command(ctx, p);
        }
        finally
        {
            foreach (var p in ptrs) if (p != 0) Marshal.FreeCoTaskMem(p);
        }
    }
}
