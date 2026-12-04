# UX psychology: why people enjoy a tool like Movie House, and what we build because of it

> Phase 1 deliverable. Each principle states the evidence, what it means for Movie House, the concrete features it
> produces, and how we test that we got it right. The phase column (MVP / v1 / later) matches
> `feature-matrix.md`.
>
> Sources are cited from the research literature (author, year, venue). They were not re-read for this draft;
> the claims used here are the well-established, widely replicated ones.

## The one-sentence goal

A first-time user goes from opening a file to a finished conversion in **under 10 seconds, without reading
anything** (brief). Every principle below serves that sentence, or the feeling right after it.

## Summary

| # | Principle | Movie House promise | Key metric |
| --- | --- | --- | --- |
| 1 | Speed is a feature (Doherty threshold) | Everything answers in under 400 ms | Launch < 1 s, probe < 400 ms, first frame < 1 s |
| 2 | Fewer choices up front (Hick's law, progressive disclosure) | One drop zone, one smart default, six goals | First convert in 2 clicks |
| 3 | Trust and control | Never surprise, never lose work | Size estimate within ±15 %; originals never written |
| 4 | Progress and completion (goal gradient, peak–end) | The wait feels short; the end feels good | ETA error < 20 % after 10 % progress |
| 5 | Aesthetic–usability effect | Calm, native, smooth | 60 fps animation; Mica; follows system theme |
| 6 | Memory and habit | Movie House learns your way | Settings and positions restored after restart |
| 7 | Defaults do most of the work (default effect) | The default is right for most people | ≥ 80 % of conversions use a goal unchanged |
| 8 | Forgiveness (reversibility, loss aversion) | Every action can be undone or redone | No destructive action without undo |
| 9 | Accessibility is usability | Works for everyone, every input | Keyboard-only, Narrator, high contrast, 200 % text |

Principles 1–6 come from the brief. Principles 7–9 came out of the research and are added here.

---

## 1. Speed is a feature: the Doherty threshold

**Evidence.** Doherty and Thadani (IBM, 1982) found that productivity rises sharply when system response time
falls below about 400 ms: people stay in flow instead of waiting. Nielsen's response-time limits (1993,
from Miller 1968): **0.1 s** feels instant, **1 s** keeps the train of thought, **10 s** is the limit of
attention. Above 1 s you need feedback; above 10 s you need a percent-done indicator (Myers, CHI 1985).

**What it means for Movie House.** Speed is perceived, not only measured. Movie House must *show something useful at once*
and fill in details as they arrive.

**Features.**

| Feature | How | Phase |
| --- | --- | --- |
| Window visible in < 1 s from a cold start | Ready-to-run (ReadyToRun/AOT-friendly) startup; no network or disk scans on the startup path; FFmpeg and hardware-detection results loaded lazily from cache | MVP |
| File card appears < 100 ms after drop | Show name, size and icon from the file system immediately; `ffprobe` fills in duration, codecs, tracks within 400 ms | MVP |
| Video plays on drop in < 1 s | libmpv opens the file while probing runs in parallel | MVP |
| Thumbnail and accent colour arrive progressively | Placeholder tile, then the frame fades in (150 ms) | MVP |
| Estimate shown in < 2 s | 10-second sample encode runs in the background as soon as a goal is selected; shown as a range | MVP |
| Skeleton states, never spinners on primary screens | Layout appears at once with placeholders | MVP |
| Explorer right-click opens a warm instance | Single-instance app; second launch forwards the file over a named pipe | v1 |

**Measured by.** CI performance tests on a fixed runner: cold launch to first paint, drop to file card,
drop to first video frame, probe time per fixture. Fail the build when a budget is exceeded by > 20 %.

## 2. Fewer choices up front: Hick's law and progressive disclosure

**Evidence.** Hick (1952) and Hyman (1953): decision time grows with the logarithm of the number of equally
likely choices. Progressive disclosure (Nielsen Norman Group) shows the few options most people need and defers
the rest, which cuts errors and learning time. Choice overload (Iyengar and Lepper, 2000) lowers both
action and satisfaction when options pile up.

**What it means for Movie House.** The first screen asks one question: *what do you want to do?* It never asks
"which codec?". HandBrake's strength (hundreds of controls) stays, but one click deep.

**Features.**

| Feature | Phase |
| --- | --- |
| One large drop zone that also opens a file picker; drop works anywhere in the window and on the taskbar button | MVP (taskbar: v1) |
| Six one-click goals in plain words: *Make it smaller, Play on my phone, Play on my TV, Share on Discord, Extract the audio, Make a GIF* | MVP (GIF: v1) |
| A smart default goal is pre-selected from the file (a large 4K file → *Make it smaller*; an audio file → *Convert audio*) | MVP |
| *Adjust…* opens Advanced; Advanced opens on a plain summary ("Smaller file, same look") with a 5-step Size ↔ Quality control | MVP |
| *Show advanced settings* reveals codec, rate control, filters, tracks, container | MVP |
| Recognition over recall: device names ("iPhone", "Discord") instead of codec names; codecs shown as secondary text | MVP |

**Measured by.** Usability test with 5 first-time users (Nielsen's 5-user rule): each converts a file with no
instructions. Target: median 2 clicks and < 10 s from drop to *Convert*.

## 3. Trust and control

**Evidence.** Loss aversion (Kahneman and Tversky, 1979): losing a file hurts far more than a saved
gigabyte pleases. Shneiderman's golden rules: *permit easy reversal of actions*, *support internal locus of
control*. Inaccurate progress indicators destroy trust faster than slow ones (Harrison et al., UIST 2007).
The labour illusion (Buell and Norton, 2011): people trust and value a result more when they can see the work.

**Features.**

| Feature | Phase |
| --- | --- |
| **Originals are never overwritten**: output always gets a new name next to the source (`Name (smaller).mp4`); writing goes to a temp file and is renamed only on success | MVP |
| Size estimate *before* encoding, from a 10-second sample encode, shown as a range | MVP |
| Honest ETA: only shown after enough progress to be reliable; smoothed; shows "about" | MVP |
| 10-second preview of the result before committing | v1 |
| Side-by-side quality compare (split slider) on the result | v1 |
| *Details* shows the exact FFmpeg command and live log (the labour illusion, plus transparency for experts) | MVP |
| *Copy command* in Advanced, for people who want to run FFmpeg themselves | v1 |
| Hardware encoder fallback is stated in plain words ("Your GPU can't encode AV1, using the CPU: slower") | MVP |
| Re-queue / *Convert again…* with the same or changed settings | MVP |

**Measured by.** Fixture tests: estimate vs actual size within ±15 % on 90 % of fixtures; no test ever writes to
a source path (asserted by a file-system guard in the test harness).

## 4. Progress and completion: goal gradient and peak–end

**Evidence.** The goal-gradient effect (Hull 1932; Kivetz, Urminsky and Zheng, 2006): effort and engagement
rise as people approach a goal. The endowed-progress effect (Nunes and Drèze, 2006): progress that starts
above zero is more motivating. Peak–end rule (Kahneman et al., 1993): we remember an experience by its most
intense moment and its end. Progress bars that accelerate towards the end feel faster (Harrison et al., 2007).

**Features.**

| Feature | Phase |
| --- | --- |
| Progress ring on the job card (MVP); progress on the taskbar button (v1) | MVP / v1 |
| Progress starts with visible preparation steps ("Reading file", "Testing GPU") so the bar never sits at 0 % | MVP |
| Smooth, monotonic progress with a slight ease towards the end; never jumps backwards | MVP |
| The "Done" moment: a calm card, **"Done — saved 1.2 GB"**, before/after size, time taken, *Play result*, *Show in folder*, *Compare* | MVP |
| Windows notification with the same summary when Movie House is in the background | MVP |
| *When all done*: notify, sleep, shut down | v1 |
| A quiet checkmark animation (≤ 400 ms), no confetti | MVP |

**Measured by.** ETA error < 20 % once progress passes 10 % on the fixture suite; the Done card appears for every
finished job (UI test).

## 5. Aesthetic–usability effect

**Evidence.** Kurosu and Kashimura (CHI 1995) and Tractinsky (2000): people rate attractive interfaces as easier
to use, and forgive small problems in them. Smooth motion at the display rate signals quality; dropped frames
signal fragility.

**Features.**

| Feature | Phase |
| --- | --- |
| Native WinUI 3: Mica backdrop, Fluent type ramp (Segoe UI Variable), rounded corners, system accent | MVP |
| Light and dark themes following Windows, plus a manual override | MVP |
| Accent colour taken from the current video's thumbnail (dominant colour, adjusted to pass contrast) | v1 |
| Motion: 150–300 ms connected animations; all motion turned off when Windows "Animation effects" is off | MVP |
| Player chrome fades after 2 s of no input; never covers subtitles | MVP |

**Measured by.** An animation test that records frame times during the drop → card transition; no frame > 16.7 ms on
the CI reference machine (best effort; GPU-less runners skip it).

## 6. Memory and habit

**Evidence.** Habits form when the same cue leads to the same action in the same context (Wood and Neal, 2007).
Software supports this by remembering: the user's last choice becomes the next default. Recognition beats recall
(Nielsen heuristics).

**Features.**

| Feature | Phase |
| --- | --- |
| Last goal and settings remembered per input type (video, audio, image sequence) | MVP |
| Resume playback where you stopped, per file (hash of path + size + mtime) | MVP |
| Recent files on Home, with state ("Paused at 18:02", "Converted · saved 1.2 GB") | MVP |
| Favourite presets pinned next to the six goals | v1 |
| Jump lists on the taskbar icon: recent files and favourite goals | v1 |
| Batch rename patterns remembered | v1 |

**Measured by.** UI test: restart the app; last goal, window size, theme and playback positions are restored.

## 7. Defaults do most of the work (added)

**Evidence.** The default effect (Johnson and Goldstein, *Science* 2003): most people keep the default. That gives
the default a duty to be good.

**Features.** Goal presets are tuned per source (resolution, HDR, frame rate); the hardware encoder is used when
it is present and good enough for that goal; audio is copied when it is already compatible; HDR is kept for *TV*
and tone-mapped for *phone* and *Discord*. Phase: MVP.

**Measured by.** Telemetry is **off** (privacy); instead, the 5-user study counts how often people change a goal's
settings.

## 8. Forgiveness (added)

**Evidence.** Shneiderman: *permit easy reversal*. People explore more when mistakes are cheap.

**Features.** Remove from queue is undoable (toast with *Undo*, 5 s); cancelled jobs can be re-queued; a crashed or
interrupted queue resumes on next start; settings changes in Advanced have *Reset to goal*. Phase: MVP.

## 9. Accessibility is usability (added; required by the brief)

**Evidence.** WCAG 2.2; curb-cut effect: features for disabilities help everyone (captions, keyboard shortcuts).

**Features.**

| Feature | Phase |
| --- | --- |
| Every action reachable by keyboard; visible focus; logical tab order | MVP |
| YouTube-style player keys: Space/K play-pause, J/L ±10 s, ←/→ ±5 s, ↑/↓ volume, M mute, F full screen, C captions, `,`/`.` frame step, `<`/`>` speed, 0–9 seek to 0–90 % | MVP (frame step, speed and 0–9: v1) |
| Narrator: every control named; progress announced at 10 % steps and on completion | MVP |
| High-contrast themes honoured; no information by colour alone | MVP |
| Text scales to 200 % without clipping; touch targets ≥ 44 px | MVP |
| Subtitles styling override (size, background) for readability | v1 |

**Measured by.** Accessibility Insights for Windows automated checks in CI; a manual Narrator pass per release.

---

## Common-sense features from the brief, mapped

| Feature | Principle | Phase |
| --- | --- | --- |
| Drag-and-drop anywhere, including onto the taskbar button | 2 | MVP / v1 |
| Right-click **Convert with Movie House** in Explorer | 1, 6 | v1 |
| One-click goals (*smaller, phone, TV, Discord, audio, GIF*) | 2, 7 | MVP (GIF: v1) |
| Batch rename patterns | 6 | v1 |
| Notify or shut down when done | 4 | MVP (notify) / v1 (shut down) |
| Play while converting (*Watch so far*) | 1, 3 | v1 |
| Side-by-side quality compare | 3 | v1 |
| Keyboard-first control | 9 | MVP |
| Full accessibility | 9 | MVP |

## Anti-patterns we avoid

- Upsell dialogs, nags, bundled offers, or "Pro" locks (common in commercial converters).
- Modal dialogs during encoding; the queue never blocks the UI.
- Spinners with no text; progress bars that go backwards; ETAs that jump.
- Codec names as the first thing a new user sees.
- Silent quality loss: when Movie House changes resolution, HDR or audio, the summary says so in words.

## References

- Buell, R. W. and Norton, M. I. (2011). The labor illusion: How operational transparency increases perceived value. *Management Science* 57(9).
- Doherty, W. J. and Thadani, A. J. (1982). *The Economic Value of Rapid Response Time*. IBM report GE20-0752.
- Harrison, C., Amento, B., Kuznetsov, S. and Bell, R. (2007). Rethinking the progress bar. *UIST 2007*.
- Hick, W. E. (1952). On the rate of gain of information. *Quarterly Journal of Experimental Psychology* 4(1).
- Hyman, R. (1953). Stimulus information as a determinant of reaction time. *Journal of Experimental Psychology* 45(3).
- Iyengar, S. S. and Lepper, M. R. (2000). When choice is demotivating. *Journal of Personality and Social Psychology* 79(6).
- Johnson, E. J. and Goldstein, D. (2003). Do defaults save lives? *Science* 302.
- Kahneman, D. and Tversky, A. (1979). Prospect theory. *Econometrica* 47(2).
- Kahneman, D., Fredrickson, B. L., Schreiber, C. A. and Redelmeier, D. A. (1993). When more pain is preferred to less: Adding a better end. *Psychological Science* 4(6).
- Kivetz, R., Urminsky, O. and Zheng, Y. (2006). The goal-gradient hypothesis resurrected. *Journal of Marketing Research* 43(1).
- Kurosu, M. and Kashimura, K. (1995). Apparent usability vs. inherent usability. *CHI 1995 Companion*.
- Myers, B. A. (1985). The importance of percent-done progress indicators for computer-human interfaces. *CHI 1985*.
- Nielsen, J. (1993). *Usability Engineering*, ch. 5 (response time limits); [Response Times: The 3 Important Limits](https://www.nngroup.com/articles/response-times-3-important-limits/).
- Nielsen Norman Group. [Progressive Disclosure](https://www.nngroup.com/articles/progressive-disclosure/).
- Nunes, J. C. and Drèze, X. (2006). The endowed progress effect. *Journal of Consumer Research* 32(4).
- Shneiderman, B. *Designing the User Interface*: the eight golden rules.
- Tractinsky, N., Katz, A. S. and Ikar, D. (2000). What is beautiful is usable. *Interacting with Computers* 13(2).
- W3C (2023). [Web Content Accessibility Guidelines 2.2](https://www.w3.org/TR/WCAG22/).
- Wood, W. and Neal, D. T. (2007). A new look at habits and the habit–goal interface. *Psychological Review* 114(4).
