using System.IO;
using System.Windows;
using System.Windows.Threading;
using ClipHawk.Models;
using ClipHawk.Views;

namespace ClipHawk.Services;

/// <summary>
/// <c>ClipHawk.exe --self-test &lt;file&gt;</c>: checks timecode and the sample projects (tracks, clips that don't
/// overlap, markers), then opens every page in light and dark mode and every project in the Editor (checking every clip
/// is drawn on the timeline), picks every tool and tries the Projects filters. Writes PASS/FAIL lines to the file and
/// exits with the number of failures.
/// Used by CI.
/// </summary>
public static class SelfTest
{
    public static string? OutputFile { get; set; }
    public static bool IsRunning => OutputFile != null;

    private static readonly List<string> Lines = [];
    private static int _failures;

    public static void RecordUnhandled(Exception ex) => Fail("unhandled", new Exception(ex.ToString().Replace(Environment.NewLine, " | ")));

    /// <summary>Each line goes to the file straight away, so a hang or crash still leaves a trail in CI.</summary>
    private static void Write(string line)
    {
        Lines.Add(line);
        try { File.AppendAllText(OutputFile!, line + Environment.NewLine); } catch { /* best effort */ }
    }

    private static void Pass(string what) => Write($"PASS  {what}");

    private static void Fail(string what, Exception ex)
    {
        _failures++;
        Write($"FAIL  {what}: {ex.GetType().Name}: {ex.Message}");
    }

    /// <summary>Called at startup: clears the output file and, if the run hangs, writes what it was doing and exits.</summary>
    public static void StartWatchdog()
    {
        try { File.WriteAllText(OutputFile!, ""); } catch { /* best effort */ }
        _watchdog = new System.Threading.Timer(_ =>
        {
            try { File.AppendAllText(OutputFile!, $"FAIL  watchdog: still running after 4 minutes (last step: {_current})" + Environment.NewLine); } catch { }
            Environment.Exit(99);
        }, null, TimeSpan.FromMinutes(4), Timeout.InfiniteTimeSpan);
    }

    private static System.Threading.Timer? _watchdog;
    private static volatile string _current = "starting up";

    private static async Task Check(string what, Func<Task> action)
    {
        _current = what;
        try { await action(); Pass(what); }
        catch (Exception ex) { Fail(what, ex); }
    }

    private static Task Check(string what, Action action) => Check(what, () => { action(); return Task.CompletedTask; });

    private static void Expect(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    public static Task Idle() => Application.Current.Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle).Task;

    private static async Task<EditorView> Open(MainWindow window, Project project)
    {
        window.OpenProject(project);
        await Idle();
        var view = window.CurrentPage as EditorView ?? throw new InvalidOperationException("Editor not shown");
        Expect(view.Project == project, $"opened {project.Title} but the Editor shows {view.Project.Title}");
        return view;
    }

    public static async Task<int> RunAsync(MainWindow window)
    {
        Write($"ClipHawk {App.VersionText} self-test, {DateTime.Now:yyyy-MM-dd h:mm tt}");

        await Check("timecode", () =>
        {
            Expect(Timecode.Full(0, 30) == "00:00:00:00", Timecode.Full(0, 30));
            Expect(Timecode.Full(83.5, 30) == "00:01:23:15", Timecode.Full(83.5, 30));
            Expect(Timecode.Full(3661, 24) == "01:01:01:00", Timecode.Full(3661, 24));
            Expect(Timecode.Short(136) == "2:16" && Timecode.Short(3725) == "1:02:05", "short timecode");
        });

        foreach (var p in SampleProjects.All)
            await Check($"{p.Title}: sample data", () =>
            {
                Expect(p.Media.Count >= 5, "the media bin needs at least 5 items");
                Expect(p.VideoTracks.Any() && p.AudioTracks.Any(), "needs video and audio tracks");
                Expect(p.Tracks.Select(t => t.Name).Distinct().Count() == p.Tracks.Count, "track names repeat");
                Expect(p.Duration > 10 && p.Playhead >= 0 && p.Playhead <= p.Duration, $"length {p.Duration}, playhead {p.Playhead}");
                foreach (var t in p.Tracks)
                {
                    var clips = t.Clips.OrderBy(c => c.Start).ToList();
                    Expect(clips.All(c => c.Duration > 0 && c.Start >= 0), $"{t.Name} has an empty clip");
                    for (int i = 1; i < clips.Count; i++)
                        Expect(clips[i].Start >= clips[i - 1].End - 0.001, $"{t.Name}: {clips[i - 1].Name} overlaps {clips[i].Name}");
                }
                Expect(p.Markers.All(m => m.Time >= 0 && m.Time <= p.Duration), "a marker is past the end");
                Expect(FrameArt.Frame(p).Width > 0, "no preview frame");
            });

        await Check("every tool has a unique key, icon, hint and shortcut", () =>
        {
            Expect(Tools.All.Select(t => t.Key).Distinct().Count() == Tools.All.Count, "duplicate tool keys");
            var keys = Tools.All.Select(t => t.Shortcut).ToList();
            Expect(keys.Distinct().Count() == keys.Count, "two tools share a shortcut");
            Expect(Tools.All.All(t => !string.IsNullOrEmpty(t.Glyph) && !string.IsNullOrEmpty(t.Hint)), "a tool is missing its icon or hint");
        });

        foreach (var mode in new[] { AppTheme.Light, AppTheme.Dark })
        {
            App.ApplyTheme(mode);
            foreach (var module in ModuleCatalog.All)
                await Check($"{mode}: open {module.Title}", async () =>
                {
                    window.GoTo(module.Key, force: true);
                    await Idle();
                    Expect(window.CurrentPage != null, "no page");
                });

            foreach (var p in SampleProjects.All)
                await Check($"{mode}: Editor shows {p.Title}", async () =>
                {
                    var view = await Open(window, p);
                    await Idle();
                    Expect(view.PixelsPerSecond > 0, "the timeline wasn't laid out");
                    Expect(view.ClipsShown == p.ClipCount, $"{view.ClipsShown} clips drawn, expected {p.ClipCount}");
                });
        }
        App.ApplyTheme(AppTheme.Light);

        await Check("Editor: every tool can be picked", async () =>
        {
            var editor = await Open(window, SampleProjects.RoadTrip);
            foreach (var t in Tools.All)
            {
                editor.SelectTool(t.Key);
                await Idle();
                Expect(editor.Tool == t, $"picked {t.Name} but {editor.Tool.Name} is active");
            }
            editor.SelectTool("select");
        });

        await Check("Projects: filters", async () =>
        {
            window.GoTo("projects", force: true);
            await Idle();
            var view = window.CurrentPage as ProjectsView ?? throw new InvalidOperationException("Projects not shown");
            Expect(view.Shown.Count() == SampleProjects.All.Length, "All doesn't show every project");
            view.SetFilter("Starred");
            Expect(view.Shown.All(p => p.Starred) && view.Shown.Any(), "Starred filter");
            view.SetFilter("Short");
            Expect(view.Shown.Single() == SampleProjects.MorningShort, "Short filter");
            view.SetFilter("Wedding");
            Expect(view.Shown.Single() == SampleProjects.Wedding, "Wedding filter");
        });

        Write(_failures == 0 ? "All checks passed." : $"{_failures} check(s) failed.");
        _watchdog?.Dispose();
        return _failures;
    }
}
