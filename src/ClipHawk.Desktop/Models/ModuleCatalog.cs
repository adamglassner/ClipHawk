namespace ClipHawk.Models;

/// <summary>
/// Every section of ClipHawk. Home, Editor and Projects have their own preview pages; everything else uses the generic
/// ComingSoonView built from this data. Add a module here and it appears in the sidebar automatically.
/// </summary>
public static class ModuleCatalog
{
    public static readonly ModuleInfo Home = new()
    {
        Key = "home", Title = "Home", Glyph = Ic.Home, IsComingSoon = false,
        Tagline = "Recent projects, new-sequence presets and what's in this preview.",
    };

    public static readonly ModuleInfo Editor = new()
    {
        Key = "editor", Title = "Editor", Glyph = Ic.VideoClip, IsComingSoon = false,
        Tagline = "The workspace: media bin, Program monitor, inspector and timeline.",
    };

    public static readonly ModuleInfo Projects = new()
    {
        Key = "projects", Title = "Projects", Glyph = Ic.VideoClips, IsComingSoon = false,
        Tagline = "Every project you've worked on, plus presets for new sequences.",
    };

    public static readonly IReadOnlyList<ModuleInfo> Sidebar =
    [
        Home,
        Editor,
        Projects,
        new()
        {
            Key = "media", Title = "Media & import", Glyph = Ic.Import,
            Tagline = "Import footage, organize bins and make proxies.",
            Description = "Bring in video, audio and images from your drives, cameras, phones and memory cards, keep them in bins with labels, ratings and searchable metadata, and let ClipHawk make lightweight proxies so 4K and 8K footage edits smoothly on any PC. Relink missing media, preview clips in the Source monitor and mark In and Out points before they go on the timeline.",
            PrimaryAction = "Import media",
            Kpis = ["Clips", "Bins", "Proxies"],
            Columns = ["Name", "Type", "Duration", "Imported"],
            Features =
            [
                "Import video, audio and images",
                "Ingest from cameras and memory cards",
                "Bins, labels, ratings and metadata",
                "Proxies for 4K, 6K and 8K footage",
                "Source monitor with In and Out points",
                "Relink missing media",
                "Search across every bin",
                "Open Premiere Pro, Final Cut Pro (FCPXML), DaVinci Resolve and CapCut projects",
            ],
        },
        new()
        {
            Key = "timeline", Title = "Timeline editing", Glyph = Ic.Cut,
            Tagline = "Cut, trim, ripple and arrange clips on tracks.",
            Description = "Build your edit on unlimited video and audio tracks: drag clips in, cut them with the Razor, and trim with ripple, roll, slip and slide edits. Snapping, linked audio and video, nested sequences, multicam editing from several cameras, markers and a magnetic mode for CapCut-style quick edits. The Editor already shows the sample projects' timelines.",
            PrimaryAction = "New sequence",
            Kpis = ["Sequences", "Tracks", "Edits"],
            Columns = ["Sequence", "Length", "Tracks", "Changed"],
            Features =
            [
                "Unlimited video and audio tracks",
                "Razor, ripple, roll, slip and slide",
                "Snapping and linked audio and video",
                "Insert, overwrite and three-point editing",
                "Multicam editing",
                "Nested sequences",
                "Markers and chapters",
                "Magnetic timeline mode",
                "Undo history",
            ],
        },
        new()
        {
            Key = "effects", Title = "Effects & transitions", Glyph = Ic.Transition,
            Tagline = "Transitions, effects, keyframes, speed and masks.",
            Description = "Add cross dissolves, dips, wipes, zooms and glitch transitions between clips, and stack effects like blur, sharpen, crop, stabilize, chroma key (green screen) and picture-in-picture. Animate anything with keyframes and easing curves, change speed with slow motion, ramps and reverse, and draw masks to blur faces or license plates.",
            PrimaryAction = "Add effect",
            Kpis = ["Effects", "Transitions", "Keyframes"],
            Columns = ["Effect", "Clip", "Sequence", "Applied"],
            Features =
            [
                "Dissolves, dips, wipes and zooms",
                "Keyframes with easing curves",
                "Speed: slow motion, ramps and reverse",
                "Stabilize shaky footage",
                "Chroma key (green screen)",
                "Picture-in-picture and blend modes",
                "Masks and face blur",
                "Effect presets",
            ],
        },
        new()
        {
            Key = "color", Title = "Color", Glyph = Ic.Color,
            Tagline = "Correct and grade with wheels, curves and LUTs.",
            Description = "Fix exposure and white balance in one click, then grade the look with color wheels, curves, HSL secondaries and LUTs. Scopes (waveform, vectorscope and histogram) show exactly what's in the picture, shot matching makes two cameras look the same, and adjustment layers grade a whole scene at once. Works with log footage from modern cameras and phones.",
            PrimaryAction = "New look",
            Kpis = ["Looks", "LUTs", "Graded clips"],
            Columns = ["Look", "Clips", "Sequence", "Changed"],
            Features =
            [
                "Auto color and white balance",
                "Lift, gamma and gain wheels",
                "Curves and HSL secondaries",
                "LUTs and log footage",
                "Waveform, vectorscope and histogram",
                "Shot matching",
                "Adjustment layers",
                "HDR grading",
            ],
        },
        new()
        {
            Key = "audio", Title = "Audio", Glyph = Ic.Wave,
            Tagline = "Mix levels, clean up dialogue and add music.",
            Description = "Mix every track with faders, pan and meters, duck music under voices automatically, and clean up dialogue with noise reduction, de-reverb and loudness normalization for YouTube, broadcast and podcasts. Record voiceover straight onto the timeline, and send a mix to WaveHawk for detailed audio work.",
            PrimaryAction = "Open mixer",
            Kpis = ["Audio tracks", "Effects", "Loudness"],
            Columns = ["Track", "Level", "Effects", "Changed"],
            Features =
            [
                "Audio mixer with meters",
                "Keyframed volume and pan",
                "Auto-ducking under dialogue",
                "Noise reduction and de-reverb",
                "Loudness normalization (LUFS)",
                "Record voiceover",
                "Audio transitions and effects",
                "Send to WaveHawk",
            ],
        },
        new()
        {
            Key = "titles", Title = "Titles & captions", Glyph = Ic.Captions,
            Tagline = "Text, lower thirds, animated titles and captions.",
            Description = "Add titles, lower thirds and end cards with any font, then animate them with presets or keyframes. Speech-to-text writes captions from your dialogue for you, in the bold animated word-by-word style of short-form video or as plain subtitles, and exports them as SRT or burns them into the picture. Stickers and emoji for social posts too.",
            PrimaryAction = "Add title",
            Kpis = ["Titles", "Caption tracks", "Languages"],
            Columns = ["Title", "Style", "Sequence", "Changed"],
            Features =
            [
                "Titles, lower thirds and end cards",
                "Animated text presets",
                "Auto captions from speech",
                "Word-by-word caption styles",
                "Import and export SRT and VTT",
                "Burn-in or separate subtitles",
                "Stickers and emoji",
                "Title templates",
            ],
        },
        new()
        {
            Key = "ai", Title = "Smart tools", Glyph = Ic.Sparkle,
            Tagline = "Auto reframe, scene detection, silence removal and more.",
            Description = "Let ClipHawk do the tedious parts: reframe a 16:9 edit into vertical 9:16 for Shorts, TikTok and Reels while keeping the subject in frame, detect scene cuts in long footage, remove silences and filler words from talking-head videos, cut to the beat of the music, remove backgrounds without a green screen, and find clips by what's in them.",
            PrimaryAction = "Try a smart tool",
            Kpis = ["Reframed", "Silences removed", "Scenes found"],
            Columns = ["Tool", "Clip", "Result", "Ran"],
            Features =
            [
                "Auto reframe to 9:16, 1:1 and 4:5",
                "Scene edit detection",
                "Remove silences and filler words",
                "Beat detection and cut to music",
                "Background removal",
                "Search clips by what's in them",
                "Text-based editing from a transcript",
            ],
        },
        new()
        {
            Key = "export", Title = "Export", Glyph = Ic.Export,
            Tagline = "Render for YouTube, social, the web and the big screen.",
            Description = "Export with presets for YouTube, TikTok, Instagram, Facebook and Vimeo, or choose the codec yourself: H.264, H.265 (HEVC), AV1, ProRes and DNxHR, up to 8K and HDR. A render queue runs several exports in the background, and you can export just the audio, a still frame, a GIF or the edit decision list (EDL, XML) for other editors.",
            PrimaryAction = "Export",
            Kpis = ["Exports", "In queue", "Presets"],
            Columns = ["File", "Preset", "Length", "Exported"],
            Features =
            [
                "Presets for YouTube, TikTok, Instagram and more",
                "H.264, H.265, AV1, ProRes and DNxHR",
                "Up to 8K and HDR",
                "Hardware-accelerated rendering",
                "Background render queue",
                "Export audio, stills and GIFs",
                "EDL, XML and FCPXML for other editors",
                "Smart rendering for unchanged clips",
            ],
        },
    ];

    public static readonly ModuleInfo Settings = new()
    {
        Key = "settings", Title = "Settings", Glyph = Ic.Settings,
        Tagline = "Appearance, playback, proxies, cache, shortcuts and more.",
        Description = "Choose light or dark mode, playback resolution and hardware acceleration, where proxies and the media cache are kept and how big they can get, auto-save and backups, default sequence settings, keyboard shortcuts (with Premiere Pro, Final Cut Pro and DaVinci Resolve layouts), and make ClipHawk the default app for its project files.",
        PrimaryAction = "Save",
        Columns = ["Setting", "Value"],
        Features =
        [
            "Light, dark or match Windows",
            "Playback resolution and GPU acceleration",
            "Proxy and media cache locations",
            "Auto-save and project backups",
            "Default sequence settings",
            "Keyboard shortcuts with Premiere, Final Cut and Resolve layouts",
            "Default app for ClipHawk projects",
        ],
    };

    public static IEnumerable<ModuleInfo> All => Sidebar.Append(Settings);

    public static ModuleInfo? Find(string key) => All.FirstOrDefault(m => m.Key == key);
}
