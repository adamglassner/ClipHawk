using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using ClipHawk.Models;
using ClipHawk.Services;
using Track = ClipHawk.Models.Track;

namespace ClipHawk.Views;

/// <summary>
/// The Editor shell, laid out like Premiere Pro, DaVinci Resolve and Final Cut Pro: open projects as tabs, the media bin
/// on the left, the Program monitor in the middle, the inspector on the right, and the toolbox and timeline underneath.
/// The sample projects' bins, sequences, clips and markers are shown; playback, editing and exporting are coming soon.
/// </summary>
public sealed class EditorView : UserControl
{
    private const double RulerHeight = 30, VideoTrackHeight = 46, AudioTrackHeight = 46;

    /// <summary>The tool stays picked when you switch projects, like in Premiere.</summary>
    private static string _lastTool = "select";

    public Project Project { get; }
    public ToolInfo Tool { get; private set; }
    /// <summary>Timeline zoom in pixels per second (fits the whole sequence in the window).</summary>
    public double PixelsPerSecond { get; private set; }
    /// <summary>How many clips are drawn on the timeline (for the self-test).</summary>
    public int ClipsShown { get; private set; }

    private readonly Canvas _timeline = new() { ClipToBounds = true };
    private readonly Dictionary<string, RadioButton> _toolButtons = [];
    private readonly TextBlock _toolHint = new() { VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };

    public EditorView(Project project)
    {
        Project = project;
        Tool = Tools.Find(_lastTool) ?? Tools.Selection;
        Focusable = true;

        var root = new DockPanel();
        root.SetResourceReference(BackgroundProperty, "Brush.Workspace");
        root.Children.Add(TabsBar().Also(t => DockPanel.SetDock(t, Dock.Top)));
        root.Children.Add(StatusBar().Also(t => DockPanel.SetDock(t, Dock.Bottom)));

        var main = new Grid { Margin = new Thickness(8) };
        main.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1.25, GridUnitType.Star), MinHeight = 260 });
        main.RowDefinitions.Add(new RowDefinition { Height = new GridLength(8) });
        main.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star), MinHeight = 220 });

        var top = new Grid();
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(290) });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(290) });
        top.Children.Add(MediaBin().At(0));
        top.Children.Add(Monitor().At(2));
        top.Children.Add(Inspector().At(4));
        main.Children.Add(top.At(0, 0));
        main.Children.Add(TimelinePanel().At(0, 2));
        root.Children.Add(main);
        Content = root;

        SelectTool(Tool.Key, announce: false);
    }

    // ===== Layout =====

    private static Border Pane(UIElement child, Thickness? padding = null)
    {
        var b = new Border { Child = child, CornerRadius = new CornerRadius(12), BorderThickness = new Thickness(1), Padding = padding ?? new Thickness(12), ClipToBounds = true };
        b.SetResourceReference(Border.BackgroundProperty, "Brush.Panel");
        b.SetResourceReference(Border.BorderBrushProperty, "Brush.Border");
        return b;
    }

    private static DockPanel PanelHeader(string glyph, string title, UIElement? right = null, string? pill = null)
    {
        var head = new DockPanel { Margin = new Thickness(0, 0, 0, 10) };
        if (right != null) { DockPanel.SetDock(right, Dock.Right); head.Children.Add(right); }
        head.Children.Add(Ui.Icon(glyph, 14, "Brush.Accent").Also(i => { i.Margin = new Thickness(0, 0, 8, 0); DockPanel.SetDock(i, Dock.Left); }));
        var title_ = new StackPanel { Orientation = Orientation.Horizontal };
        title_.Children.Add(Ui.Text(title, size: 13, weight: FontWeights.SemiBold));
        if (pill != null) title_.Children.Add(Ui.Pill(pill).Also(p => p.Margin = new Thickness(8, 0, 0, 0)));
        head.Children.Add(title_);
        return head;
    }

    private FrameworkElement TabsBar()
    {
        var bar = new DockPanel { LastChildFill = false };
        var border = new Border { Child = bar, Padding = new Thickness(10, 8, 12, 0), BorderThickness = new Thickness(0, 0, 0, 1) };
        border.SetResourceReference(Border.BackgroundProperty, "Brush.PanelHeader");
        border.SetResourceReference(Border.BorderBrushProperty, "Brush.Border");

        var right = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 6) };
        right.Children.Add(Ui.ToolButton("Undo", Ic.Undo, "Undo (Ctrl+Z)"));
        right.Children.Add(Ui.ToolButton("Redo", Ic.Redo, "Redo (Ctrl+Shift+Z)"));
        right.Children.Add(Ui.Separator());
        right.Children.Add(Ui.ToolButton("Sharing projects", Ic.Share, "Share"));
        right.Children.Add(Ui.SoonButton("Exporting video", Ic.Export, "Export", "PrimaryButton", "Export the sequence (Ctrl+M)").Also(b => { b.Margin = new Thickness(8, 0, 0, 0); b.Padding = new Thickness(12, 6, 14, 6); }));
        DockPanel.SetDock(right, Dock.Right);
        bar.Children.Add(right);

        foreach (var p in SampleProjects.All)
        {
            bool current = p == Project;
            var row = new StackPanel { Orientation = Orientation.Horizontal };
            row.Children.Add(Ui.Dot(p.Color, 8).Also(d => d.Margin = new Thickness(0, 0, 8, 0)));
            row.Children.Add(Ui.Text(p.FileName, size: 12.5, weight: current ? FontWeights.SemiBold : FontWeights.Normal, muted: !current));
            var tab = new Border
            {
                Child = row, Padding = new Thickness(14, 8, 16, 8), Margin = new Thickness(0, 0, 4, 0), CornerRadius = new CornerRadius(9, 9, 0, 0),
                Cursor = current ? null : Cursors.Hand, BorderThickness = new Thickness(1, 1, 1, 0),
                ToolTip = $"{p.Title}\n{p.FormatText} · {p.DurationText} · {p.ClipsText}",
            };
            if (current)
            {
                tab.SetResourceReference(Border.BackgroundProperty, "Brush.Panel");
                tab.SetResourceReference(Border.BorderBrushProperty, "Brush.Border");
            }
            else
            {
                tab.Background = Brushes.Transparent;
                tab.BorderBrush = Brushes.Transparent;
                var target = p;
                tab.MouseLeftButtonUp += (_, _) => MainWindow.Instance?.OpenProject(target);
            }
            System.Windows.Automation.AutomationProperties.SetName(tab, p.Title);
            bar.Children.Add(tab);
        }
        return border;
    }

    private FrameworkElement MediaBin()
    {
        var dock = new DockPanel();
        var import = new Button { Style = Ui.S("LinkButton"), Content = "Import", Tag = "Importing media" };
        import.Click += (s, _) => Toaster.Soon(s);
        dock.Children.Add(PanelHeader(Ic.Folder, "Media", import).Also(h => DockPanel.SetDock(h, Dock.Top)));
        dock.Children.Add(Ui.SearchBox("Search media…").Also(s => { DockPanel.SetDock(s, Dock.Top); s.Margin = new Thickness(0, 0, 0, 10); }));
        dock.Children.Add(Ui.Text($"{Project.Media.Count} items · {Project.Title}", muted: true, size: 11.5).Also(t => { DockPanel.SetDock(t, Dock.Bottom); t.Margin = new Thickness(0, 8, 0, 0); }));

        var list = new StackPanel();
        foreach (var m in Project.Media) list.Children.Add(MediaRow(m));
        dock.Children.Add(new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = list, Focusable = false });
        return Pane(dock);
    }

    private Button MediaRow(MediaItem m)
    {
        var row = new DockPanel();
        var thumb = new Border { Width = 64, Height = 36, CornerRadius = new CornerRadius(6), ClipToBounds = true, Margin = new Thickness(0, 0, 10, 0) };
        if (m.Kind == MediaKind.Audio || m.Kind == MediaKind.Title)
        {
            thumb.Background = FrameArt.Solid(m.Color);
            thumb.Child = Ui.Icon(m.Glyph, 16).Also(i => { i.Foreground = Brushes.White; i.HorizontalAlignment = HorizontalAlignment.Center; });
        }
        else thumb.Child = new Image { Source = FrameArt.Thumb(m.Color, Project), Stretch = Stretch.UniformToFill };
        DockPanel.SetDock(thumb, Dock.Left);
        row.Children.Add(thumb);
        row.Children.Add(Ui.Text(Timecode.Short(m.Duration), muted: true, size: 11).Also(t => { DockPanel.SetDock(t, Dock.Right); t.Margin = new Thickness(6, 0, 0, 0); }));
        var texts = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        texts.Children.Add(Ui.Text(m.Name, size: 12.5));
        texts.Children.Add(Ui.Text(m.Format, muted: true, size: 11));
        row.Children.Add(texts);
        var b = new Button { Style = Ui.S("BaseButton"), Content = row, HorizontalContentAlignment = HorizontalAlignment.Stretch, Padding = new Thickness(6), Tag = "Previewing clips in the Source monitor", ToolTip = $"{m.Name}\n{m.Format}" };
        b.Click += (s, _) => Toaster.Soon(s);
        System.Windows.Automation.AutomationProperties.SetName(b, m.Name);
        return b;
    }

    private FrameworkElement Monitor()
    {
        var dock = new DockPanel();
        var fit = Ui.Chip("Fit · Full quality");
        dock.Children.Add(PanelHeader(Ic.Tv, $"Program: {Project.Title}", fit).Also(h => DockPanel.SetDock(h, Dock.Top)));

        // Transport: timecode, buttons, duration.
        var transport = new DockPanel { Margin = new Thickness(0, 10, 0, 0) };
        transport.Children.Add(Ui.Text(Timecode.Full(Project.Playhead, Project.Fps), size: 14, weight: FontWeights.SemiBold, brushKey: "Brush.Accent")
            .Also(t => { DockPanel.SetDock(t, Dock.Left); t.FontFamily = new FontFamily("Consolas"); t.ToolTip = "Playhead position"; }));
        transport.Children.Add(Ui.Text(Timecode.Full(Project.Duration, Project.Fps), muted: true, size: 14)
            .Also(t => { DockPanel.SetDock(t, Dock.Right); t.FontFamily = new FontFamily("Consolas"); t.ToolTip = "Sequence length"; }));
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
        buttons.Children.Add(Ui.ToolButton("Marking In points", Ic.ChevronLeft, "Mark In (I)"));
        buttons.Children.Add(Ui.ToolButton("Going to the previous edit", Ic.Previous, "Go to previous edit (Up)"));
        buttons.Children.Add(Ui.ToolButton("Stepping back a frame", Ic.StepBack, "Step back one frame (Left)"));
        var play = Ui.SoonButton("Playback", Ic.Play, null, "PrimaryButton", "Play / pause (Space)");
        play.Padding = new Thickness(12, 7, 12, 7);
        play.Margin = new Thickness(6, 0, 6, 0);
        buttons.Children.Add(play);
        buttons.Children.Add(Ui.ToolButton("Stepping forward a frame", Ic.StepForward, "Step forward one frame (Right)"));
        buttons.Children.Add(Ui.ToolButton("Going to the next edit", Ic.Next, "Go to next edit (Down)"));
        buttons.Children.Add(Ui.ToolButton("Marking Out points", Ic.ChevronRight, "Mark Out (O)"));
        buttons.Children.Add(Ui.Separator());
        buttons.Children.Add(Ui.ToolButton("Adding markers", Ic.Flag, "Add marker (M)"));
        buttons.Children.Add(Ui.ToolButton("Exporting a still frame", Ic.Camera, "Export frame (Ctrl+Shift+E)"));
        buttons.Children.Add(Ui.ToolButton("Full-screen playback", Ic.FullScreen, "Full screen (Ctrl+`)"));
        transport.Children.Add(buttons);
        DockPanel.SetDock(transport, Dock.Bottom);
        dock.Children.Add(transport);

        // The picture, letterboxed in the monitor at the sequence's shape (wide or vertical).
        var screen = new Border { CornerRadius = new CornerRadius(8), ClipToBounds = true };
        screen.SetResourceReference(Border.BackgroundProperty, "Brush.Monitor");
        var picture = new Image { Source = FrameArt.Frame(Project), Stretch = Stretch.Uniform, Margin = new Thickness(10) };
        RenderOptions.SetBitmapScalingMode(picture, BitmapScalingMode.HighQuality);
        var grid = new Grid();
        grid.Children.Add(picture);
        var badge = new Border { CornerRadius = new CornerRadius(6), Padding = new Thickness(8, 3, 8, 3), Margin = new Thickness(16), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, Background = new SolidColorBrush(Color.FromArgb(170, 0, 0, 0)) };
        badge.Child = new TextBlock { Text = $"Still preview · {Project.SizeText}", Foreground = Brushes.White, FontSize = 11 };
        grid.Children.Add(badge);
        screen.Child = grid;
        dock.Children.Add(screen);
        return Pane(dock);
    }

    private FrameworkElement Inspector()
    {
        var sp = new StackPanel();
        sp.Children.Add(PanelHeader(Ic.Options, "Inspector"));
        sp.Children.Add(new TextBlock { Text = "SEQUENCE", Style = Ui.S("SectionLabel") });
        void Field(string label, string value)
        {
            var row = new DockPanel { Margin = new Thickness(0, 3, 0, 3) };
            row.Children.Add(Ui.Text(label, muted: true, size: 12).Also(t => { t.Width = 92; DockPanel.SetDock(t, Dock.Left); }));
            row.Children.Add(Ui.Text(value, size: 12, weight: FontWeights.SemiBold));
            sp.Children.Add(row);
        }
        Field("Name", Project.Title);
        Field("Frame size", Project.SizeText + (Project.Vertical ? " (vertical)" : ""));
        Field("Frame rate", $"{Project.Fps:0.##} fps");
        Field("Length", Timecode.Full(Project.Duration, Project.Fps));
        Field("Tracks", $"{Project.VideoTracks.Count()} video, {Project.AudioTracks.Count()} audio");
        Field("Clips", Project.ClipCount.ToString());
        Field("Markers", Project.Markers.Count.ToString());

        sp.Children.Add(new DockPanel { Margin = new Thickness(0, 16, 0, 6) }.Also(d =>
        {
            d.Children.Add(Ui.Pill().Also(p => DockPanel.SetDock(p, Dock.Right)));
            d.Children.Add(new TextBlock { Text = "EFFECT CONTROLS", Style = Ui.S("SectionLabel"), Margin = new Thickness(0) });
        }));
        foreach (var (glyph, name) in new[] { (Ic.Move, "Motion"), (Ic.Contrast, "Opacity"), (Ic.Speed, "Time remapping"), (Ic.Speaker, "Volume"), (Ic.Color, "Color") })
        {
            var row = new DockPanel { Margin = new Thickness(0, 4, 0, 4) };
            row.Children.Add(Ui.Icon(glyph, 13, "Brush.TextMuted").Also(i => { i.Margin = new Thickness(0, 0, 8, 0); DockPanel.SetDock(i, Dock.Left); }));
            row.Children.Add(Ui.Skeleton(70, 8).Also(s => DockPanel.SetDock(s, Dock.Right)));
            row.Children.Add(Ui.Text(name, size: 12));
            sp.Children.Add(row);
        }
        sp.Children.Add(Ui.Wrap("Select a clip to change its position, scale, opacity, speed, volume and color, with keyframes. Coming soon.", muted: true, size: 11.5, lineHeight: 16).Also(t => t.Margin = new Thickness(0, 8, 0, 0)));
        return Pane(new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = sp, Focusable = false });
    }

    private FrameworkElement TimelinePanel()
    {
        var dock = new DockPanel();

        // Header: sequence name, timecode, timeline toggles.
        var head = new DockPanel { Margin = new Thickness(0, 0, 0, 8) };
        var toggles = new StackPanel { Orientation = Orientation.Horizontal };
        toggles.Children.Add(Ui.ToolButton("Snapping", Ic.Target, "Snap in timeline (S)"));
        toggles.Children.Add(Ui.ToolButton("Linked selection", Ic.Link, "Linked selection"));
        toggles.Children.Add(Ui.ToolButton("Adding markers", Ic.Flag, "Add marker (M)"));
        toggles.Children.Add(Ui.Separator());
        toggles.Children.Add(Ui.ToolButton("Zooming the timeline", Ic.ZoomOut, "Zoom out (-)"));
        toggles.Children.Add(Ui.ToolButton("Zooming the timeline", Ic.ZoomIn, "Zoom in (=)"));
        toggles.Children.Add(Ui.ToolButton("Fitting the sequence", Ic.FitWidth, "Zoom to sequence (\\)"));
        DockPanel.SetDock(toggles, Dock.Right);
        head.Children.Add(toggles);
        head.Children.Add(Ui.Icon(Ic.VideoClips, 14, "Brush.Accent").Also(i => { i.Margin = new Thickness(0, 0, 8, 0); DockPanel.SetDock(i, Dock.Left); }));
        head.Children.Add(Ui.Text(Project.Title, size: 13, weight: FontWeights.SemiBold).Also(t => { t.Margin = new Thickness(0, 0, 14, 0); DockPanel.SetDock(t, Dock.Left); }));
        head.Children.Add(Ui.Text(Timecode.Full(Project.Playhead, Project.Fps), size: 13, weight: FontWeights.SemiBold, brushKey: "Brush.Accent").Also(t => { t.FontFamily = new FontFamily("Consolas"); DockPanel.SetDock(t, Dock.Left); }));
        _toolHint.SetResourceReference(TextBlock.ForegroundProperty, "Brush.TextMuted");
        _toolHint.FontSize = 12;
        _toolHint.Margin = new Thickness(16, 0, 10, 0);
        head.Children.Add(_toolHint);
        DockPanel.SetDock(head, Dock.Top);
        dock.Children.Add(head);

        // Toolbox on the left.
        var tools = new StackPanel();
        foreach (var t in Tools.All)
        {
            var rb = new RadioButton { GroupName = "TimelineTools", ToolTip = t.Tooltip, Style = ToolRadioStyle(), Content = t.Glyph, Margin = new Thickness(0, 1, 0, 1) };
            var tool = t;
            rb.Checked += (_, _) => { if (Tool != tool) SelectTool(tool.Key); };
            System.Windows.Automation.AutomationProperties.SetName(rb, t.Name);
            _toolButtons[t.Key] = rb;
            tools.Children.Add(rb);
        }
        var toolbox = new Border { Width = 50, Padding = new Thickness(0, 0, 6, 0), BorderThickness = new Thickness(0, 0, 1, 0), Margin = new Thickness(0, 0, 8, 0), Child = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = tools, Focusable = false } };
        toolbox.SetResourceReference(Border.BorderBrushProperty, "Brush.Border");
        DockPanel.SetDock(toolbox, Dock.Left);
        dock.Children.Add(toolbox);

        // Track headers + the timeline itself, scrolling together if there are many tracks.
        var body = new Grid();
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(118) });
        body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var headers = new StackPanel();
        headers.Children.Add(new Border { Height = RulerHeight });
        foreach (var t in Project.Tracks) headers.Children.Add(TrackHeader(t));
        body.Children.Add(headers.At(0));
        _timeline.Height = RulerHeight + Project.Tracks.Sum(t => t.IsAudio ? AudioTrackHeight : VideoTrackHeight);
        _timeline.VerticalAlignment = VerticalAlignment.Top;
        _timeline.SetResourceReference(Panel.BackgroundProperty, "Brush.Timeline");
        _timeline.SizeChanged += (_, e) => { if (e.WidthChanged) DrawTimeline(); };
        body.Children.Add(_timeline.At(1));
        var frame = new Border { CornerRadius = new CornerRadius(8), ClipToBounds = true, BorderThickness = new Thickness(1), Child = body };
        frame.SetResourceReference(Border.BorderBrushProperty, "Brush.Border");
        frame.SetResourceReference(Border.BackgroundProperty, "Brush.Timeline");
        dock.Children.Add(new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = frame, Focusable = false });
        return Pane(dock, new Thickness(12, 10, 12, 12));
    }

    private static FrameworkElement TrackHeader(Track t)
    {
        var row = new DockPanel { LastChildFill = false };
        var border = new Border { Height = t.IsAudio ? AudioTrackHeight : VideoTrackHeight, Padding = new Thickness(8, 0, 4, 0), BorderThickness = new Thickness(0, 1, 1, 0), Child = row };
        border.SetResourceReference(Border.BackgroundProperty, "Brush.TrackHeader");
        border.SetResourceReference(Border.BorderBrushProperty, "Brush.Border");
        row.Children.Add(Ui.Text(t.Name, size: 12.5, weight: FontWeights.SemiBold).Also(x => { x.Width = 26; DockPanel.SetDock(x, Dock.Left); }));
        Button Toggle(string feature, string glyph, string tip)
        {
            var b = Ui.ToolButton(feature, glyph, tip);
            b.MinWidth = 24; b.MinHeight = 24; b.Padding = new Thickness(4);
            if (b.Content is StackPanel { Children.Count: > 0 } sp && sp.Children[0] is TextBlock tb) tb.FontSize = 12;
            return b;
        }
        if (t.IsAudio)
        {
            row.Children.Add(Toggle("Muting tracks", Ic.Speaker, "Mute track"));
            row.Children.Add(Toggle("Solo tracks", Ic.Headphones, "Solo track"));
        }
        else
        {
            row.Children.Add(Toggle("Hiding tracks", Ic.Eye, "Toggle track output"));
            row.Children.Add(Toggle("Targeting tracks", Ic.Target, "Target track"));
        }
        row.Children.Add(Toggle("Locking tracks", Ic.Unlock, "Lock track"));
        return border;
    }

    /// <summary>Lays out the ruler, clips, markers and playhead to fit the sequence in the timeline's width.</summary>
    private void DrawTimeline()
    {
        _timeline.Children.Clear();
        double width = _timeline.ActualWidth;
        if (width <= 0) return;
        double length = Math.Max(Project.Duration * 1.04, 1);
        PixelsPerSecond = width / length;
        double X(double seconds) => seconds * PixelsPerSecond;

        // Ruler with a tick every "step" seconds and a label on the bigger ones.
        var ruler = new Border { Width = width, Height = RulerHeight, BorderThickness = new Thickness(0, 0, 0, 1) };
        ruler.SetResourceReference(Border.BackgroundProperty, "Brush.Ruler");
        ruler.SetResourceReference(Border.BorderBrushProperty, "Brush.Border");
        _timeline.Children.Add(ruler);
        double[] steps = [1, 2, 5, 10, 15, 30, 60, 120, 300];
        double step = steps.FirstOrDefault(s => s * PixelsPerSecond >= 70, 600);
        for (double s = 0; s <= length; s += step)
        {
            var tick = new Rectangle { Width = 1, Height = 8 };
            tick.SetResourceReference(Shape.FillProperty, "Brush.RulerText");
            Canvas.SetLeft(tick, X(s)); Canvas.SetTop(tick, RulerHeight - 8);
            _timeline.Children.Add(tick);
            var label = Ui.Text(Timecode.Short(s), size: 10.5, brushKey: "Brush.RulerText");
            Canvas.SetLeft(label, X(s) + 4); Canvas.SetTop(label, 3);
            _timeline.Children.Add(label);
        }

        // Tracks and clips.
        double y = RulerHeight;
        int clips = 0, index = 0;
        foreach (var t in Project.Tracks)
        {
            double h = t.IsAudio ? AudioTrackHeight : VideoTrackHeight;
            var lane = new Border { Width = width, Height = h, BorderThickness = new Thickness(0, 1, 0, 0) };
            lane.SetResourceReference(Border.BackgroundProperty, index++ % 2 == 0 ? "Brush.Timeline" : "Brush.TrackAlt");
            lane.SetResourceReference(Border.BorderBrushProperty, "Brush.Border");
            Canvas.SetTop(lane, y);
            _timeline.Children.Add(lane);
            foreach (var c in t.Clips)
            {
                var clip = ClipBlock(c, t.IsAudio, Math.Max(3, X(c.Duration) - 1), h - 8);
                Canvas.SetLeft(clip, X(c.Start));
                Canvas.SetTop(clip, y + 4);
                _timeline.Children.Add(clip);
                clips++;
            }
            y += h;
        }
        ClipsShown = clips;

        // Markers on the ruler.
        foreach (var (time, name) in Project.Markers)
        {
            var flag = new Polygon { Points = new PointCollection { new Point(0, 0), new Point(10, 0), new Point(10, 7), new Point(5, 11), new Point(0, 7) }, ToolTip = $"{name} · {Timecode.Full(time, Project.Fps)}" };
            flag.SetResourceReference(Shape.FillProperty, "Brush.Amber");
            Canvas.SetLeft(flag, X(time) - 5); Canvas.SetTop(flag, RulerHeight - 13);
            _timeline.Children.Add(flag);
        }

        // Playhead.
        var line = new Rectangle { Width = 2, Height = _timeline.Height, IsHitTestVisible = false };
        line.SetResourceReference(Shape.FillProperty, "Brush.Playhead");
        Canvas.SetLeft(line, X(Project.Playhead) - 1);
        _timeline.Children.Add(line);
        var head = new Polygon { Points = new PointCollection { new Point(0, 0), new Point(14, 0), new Point(14, 9), new Point(7, 16), new Point(0, 9) }, IsHitTestVisible = false };
        head.SetResourceReference(Shape.FillProperty, "Brush.Playhead");
        Canvas.SetLeft(head, X(Project.Playhead) - 7);
        _timeline.Children.Add(head);
    }

    private FrameworkElement ClipBlock(Clip c, bool audio, double width, double height)
    {
        var color = FrameArt.ParseColor(c.Color);
        var grid = new Grid();
        if (audio && width > 20)
        {
            // A made-up waveform so audio clips read as audio.
            var wave = new Polyline { StrokeThickness = 1, Stroke = new SolidColorBrush(Color.FromArgb(150, 255, 255, 255)), IsHitTestVisible = false };
            var rnd = new Random(c.Name.Length * 97 + (int)c.Start);
            double mid = height / 2 + 4;
            for (double x = 2; x < width - 2; x += 3)
            {
                double a = (0.25 + 0.75 * rnd.NextDouble()) * (height / 2 - 8) * (0.6 + 0.4 * Math.Sin(x / 23));
                wave.Points.Add(new Point(x, mid - a));
                wave.Points.Add(new Point(x + 1.5, mid + a));
            }
            grid.Children.Add(wave);
        }
        var name = new TextBlock { Text = c.Name, Foreground = Brushes.White, FontSize = 11, FontWeight = FontWeights.SemiBold, Margin = new Thickness(7, 4, 6, 0), VerticalAlignment = VerticalAlignment.Top, TextTrimming = TextTrimming.CharacterEllipsis };
        grid.Children.Add(name);
        var border = new Border
        {
            Width = width, Height = height, CornerRadius = new CornerRadius(5), ClipToBounds = true, Child = grid, Cursor = Cursors.Hand,
            Background = new LinearGradientBrush(FrameArt.Mix(color, Colors.White, audio ? 0.05 : 0.12), FrameArt.Mix(color, Colors.Black, 0.12), 90),
            BorderBrush = new SolidColorBrush(FrameArt.Mix(color, Colors.Black, 0.3)), BorderThickness = new Thickness(1),
            ToolTip = $"{c.Name}\n{Timecode.Full(c.Start, Project.Fps)} – {Timecode.Full(c.End, Project.Fps)} ({Timecode.Short(c.Duration)})",
            Tag = "Editing clips",
        };
        border.MouseLeftButtonUp += (s, _) => Toaster.Soon(s);
        return border;
    }

    private FrameworkElement StatusBar()
    {
        var bar = new DockPanel { LastChildFill = false };
        var border = new Border { Child = bar, Padding = new Thickness(14, 6, 14, 6), BorderThickness = new Thickness(0, 1, 0, 0) };
        border.SetResourceReference(Border.BackgroundProperty, "Brush.Panel");
        border.SetResourceReference(Border.BorderBrushProperty, "Brush.Border");
        bar.Children.Add(Ui.Text(Project.FormatText, size: 12, weight: FontWeights.SemiBold));
        bar.Children.Add(Ui.Separator());
        bar.Children.Add(Ui.Text($"{Project.DurationText} · {Project.ClipsText} · {Project.Tracks.Count} tracks · {Project.Media.Count} media files", muted: true, size: 12));
        var right = Ui.Text("Preview shell: browse the sample projects. Playback, editing and export are coming soon.", muted: true, size: 12);
        DockPanel.SetDock(right, Dock.Right);
        bar.Children.Add(right);
        return border;
    }

    // ===== Tools =====

    public void SelectTool(string key) => SelectTool(key, announce: true);

    private void SelectTool(string key, bool announce)
    {
        var tool = Tools.Find(key) ?? Tools.Selection;
        Tool = tool;
        _lastTool = tool.Key;
        if (_toolButtons.TryGetValue(tool.Key, out var rb) && rb.IsChecked != true) rb.IsChecked = true;
        _toolHint.Text = $"{tool.Name}: {tool.Hint} (coming soon)";
        _toolHint.ToolTip = _toolHint.Text;
        if (announce && !SelfTest.IsRunning && !Screenshots.IsRunning) Toaster.Soon($"The {tool.Name} tool");
    }

    /// <summary>Tool shortcuts (V, C, B…) pick tools; Space and the playback keys say playback is coming soon.</summary>
    public bool HandleKeyDown(KeyEventArgs e)
    {
        if (e.OriginalSource is TextBox || Keyboard.Modifiers != ModifierKeys.None) return false;
        switch (e.Key)
        {
            case Key.Space: case Key.J: case Key.K: case Key.L:
                Toaster.Soon("Playback");
                return true;
        }
        var tool = Tools.ForKey(e.Key);
        if (tool == null) return false;
        SelectTool(tool.Key);
        return true;
    }

    private static Style? _toolStyle;

    /// <summary>A square toolbox button: icon, hover tint, accent fill when picked.</summary>
    private static Style ToolRadioStyle()
    {
        if (_toolStyle != null) return _toolStyle;
        var template = new ControlTemplate(typeof(RadioButton));
        var bd = new FrameworkElementFactory(typeof(Border), "bd");
        bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(8));
        bd.SetValue(Border.BackgroundProperty, Brushes.Transparent);
        bd.SetValue(FrameworkElement.WidthProperty, 38.0);
        bd.SetValue(FrameworkElement.HeightProperty, 32.0);
        var icon = new FrameworkElementFactory(typeof(TextBlock), "icon");
        icon.SetBinding(TextBlock.TextProperty, new System.Windows.Data.Binding("Content") { RelativeSource = System.Windows.Data.RelativeSource.TemplatedParent });
        icon.SetResourceReference(TextBlock.FontFamilyProperty, "IconFont");
        icon.SetValue(TextBlock.FontSizeProperty, 17.0);
        icon.SetValue(TextBlock.HorizontalAlignmentProperty, HorizontalAlignment.Center);
        icon.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);
        icon.SetResourceReference(TextBlock.ForegroundProperty, "Brush.Text");
        bd.AppendChild(icon);
        template.VisualTree = bd;

        var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
        hover.Setters.Add(new Setter(Border.BackgroundProperty, new DynamicResourceExtension("Brush.ToolHover"), "bd"));
        template.Triggers.Add(hover);
        var on = new Trigger { Property = ToggleButton.IsCheckedProperty, Value = true };
        on.Setters.Add(new Setter(Border.BackgroundProperty, new DynamicResourceExtension("Brush.ToolSelected"), "bd"));
        on.Setters.Add(new Setter(TextBlock.ForegroundProperty, new DynamicResourceExtension("Brush.ToolSelectedText"), "icon"));
        on.Setters.Add(new Setter(TextBlock.FontFamilyProperty, new DynamicResourceExtension("IconFontFilled"), "icon"));
        template.Triggers.Add(on);

        _toolStyle = new Style(typeof(RadioButton));
        _toolStyle.Setters.Add(new Setter(TemplateProperty, template));
        _toolStyle.Setters.Add(new Setter(CursorProperty, Cursors.Hand));
        _toolStyle.Setters.Add(new Setter(FocusVisualStyleProperty, null));
        _toolStyle.Setters.Add(new Setter(HorizontalAlignmentProperty, HorizontalAlignment.Center));
        return _toolStyle;
    }
}
