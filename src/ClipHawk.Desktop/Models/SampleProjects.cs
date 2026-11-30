namespace ClipHawk.Models;

/// <summary>Four made-up sample projects so the shell has something to show. The people, places and businesses are
/// invented.</summary>
public static class SampleProjects
{
    // Clip colors, like Premiere's label colors.
    private const string Violet = "#7C5CE6", Iris = "#5B7BE8", Teal = "#2FA39A", Mango = "#E8A23A", Rose = "#D9547A", Forest = "#4E9A5A", Slate = "#6B7A8F", Sky = "#3DA5D9";

    public static readonly Project RoadTrip = Build(new Project
    {
        Title = "Coastal Road Trip", FileName = "Coastal Road Trip.chproj", Kind = "YouTube", Color = Teal,
        SkyTop = "#1E3D6B", SkyBottom = "#F6B26B", Hills = "#183A3A", Caption = "Day 3: Highway One",
        Starred = true, LastOpened = DateTime.Now.AddMinutes(-42), Playhead = 41.5,
        Description = "A travel vlog cut from three days of driving footage, with voiceover, music and lower-third titles.",
    }, p =>
    {
        AddMedia(p, ("Drone over the bay.mp4", MediaKind.Video, 48, "4K · 30 fps", Sky), ("Driving cam 03.mp4", MediaKind.Video, 312, "1080p · 60 fps", Teal),
              ("Cliffside walk.mov", MediaKind.Video, 95, "4K · 24 fps", Forest), ("Sunset timelapse.mp4", MediaKind.Video, 30, "4K · 30 fps", Mango),
              ("Voiceover take 2.wav", MediaKind.Audio, 140, "48 kHz · mono", Rose), ("Open Road (music).mp3", MediaKind.Audio, 186, "44.1 kHz · stereo", Violet),
              ("Route map.png", MediaKind.Image, 5, "3840 × 2160", Iris), ("Lower third", MediaKind.Title, 5, "Title", Slate));
        AddTrack(p, "V3", false, ("Day 3: Highway One", 4, 6, Slate), ("Big Sur", 52, 5, Slate), ("Thanks for watching", 128, 8, Slate));
        AddTrack(p, "V2", false, ("Route map.png", 18, 7, Iris), ("Sunset timelapse.mp4", 104, 12, Mango));
        AddTrack(p, "V1", false, ("Drone over the bay.mp4", 0, 18, Sky), ("Driving cam 03.mp4", 18, 34, Teal), ("Cliffside walk.mov", 52, 29, Forest),
              ("Driving cam 03.mp4", 81, 23, Teal), ("Sunset timelapse.mp4", 104, 32, Mango));
        AddTrack(p, "A1", true, ("Voiceover take 2.wav", 3, 58, Rose), ("Voiceover take 2.wav", 70, 44, Rose));
        AddTrack(p, "A2", true, ("Open Road (music).mp3", 0, 136, Violet));
        AddTrack(p, "A3", true, ("Driving cam 03.mp4", 18, 34, Teal), ("Driving cam 03.mp4", 81, 23, Teal));
        p.Markers.AddRange([(18, "Map"), (52, "Big Sur"), (104, "Sunset")]);
    });

    public static readonly Project Harbor = Build(new Project
    {
        Title = "Harbor Lights Café ad", FileName = "Harbor Lights ad 30s.chproj", Kind = "Ad", Color = Mango,
        SkyTop = "#0E1230", SkyBottom = "#7A3E8E", Hills = "#0B0C1E", Caption = "Open late. Every night.",
        Shared = true, LastOpened = DateTime.Now.AddHours(-5), Playhead = 21,
        Description = "A 30-second spot for a waterfront café: night exteriors, close-ups of the coffee bar, a logo and a call to action.",
    }, p =>
    {
        AddMedia(p, ("Exterior night.mov", MediaKind.Video, 22, "4K · 24 fps", Iris), ("Espresso pour.mov", MediaKind.Video, 14, "4K · 120 fps", Mango),
              ("Barista smile.mov", MediaKind.Video, 9, "4K · 24 fps", Rose), ("Logo.png", MediaKind.Image, 5, "2000 × 2000", Violet),
              ("Upbeat 30s.wav", MediaKind.Audio, 30, "48 kHz · stereo", Teal), ("VO final.wav", MediaKind.Audio, 26, "48 kHz · mono", Forest));
        AddTrack(p, "V2", false, ("Open late. Every night.", 20, 6, Slate), ("Logo.png", 26, 4, Violet));
        AddTrack(p, "V1", false, ("Exterior night.mov", 0, 7, Iris), ("Espresso pour.mov", 7, 5, Mango), ("Barista smile.mov", 12, 4, Rose), ("Exterior night.mov", 16, 14, Iris));
        AddTrack(p, "A1", true, ("VO final.wav", 1, 26, Forest));
        AddTrack(p, "A2", true, ("Upbeat 30s.wav", 0, 30, Teal));
        p.Markers.AddRange([(7, "Pour"), (26, "Logo")]);
    });

    public static readonly Project MorningShort = Build(new Project
    {
        Title = "5 AM morning routine", FileName = "Morning routine short.chproj", Kind = "Short", Color = Rose,
        Width = 1080, Height = 1920, SkyTop = "#F7C59F", SkyBottom = "#FFE8D1", Hills = "#C96A6A", Caption = "5 AM club ☕",
        Starred = true, LastOpened = DateTime.Now.AddDays(-1).AddHours(-2), Playhead = 9,
        Description = "A vertical short for TikTok, YouTube Shorts and Reels: quick cuts, captions and a trending-style track.",
    }, p =>
    {
        AddMedia(p, ("Alarm.mp4", MediaKind.Video, 6, "1080 × 1920 · 30 fps", Rose), ("Coffee.mp4", MediaKind.Video, 11, "1080 × 1920 · 60 fps", Mango),
              ("Stretch.mp4", MediaKind.Video, 15, "1080 × 1920 · 30 fps", Forest), ("Journal.mp4", MediaKind.Video, 9, "1080 × 1920 · 30 fps", Iris),
              ("Lo-fi beat.mp3", MediaKind.Audio, 60, "44.1 kHz · stereo", Violet), ("Captions", MediaKind.Title, 3, "Title", Slate));
        AddTrack(p, "V2", false, ("5 AM club ☕", 0, 3, Slate), ("coffee first", 3, 3, Slate), ("10 min stretch", 7, 3, Slate), ("write 3 things", 12, 3, Slate));
        AddTrack(p, "V1", false, ("Alarm.mp4", 0, 3, Rose), ("Coffee.mp4", 3, 4, Mango), ("Stretch.mp4", 7, 5, Forest), ("Journal.mp4", 12, 6, Iris));
        AddTrack(p, "A1", true, ("Lo-fi beat.mp3", 0, 18, Violet));
    });

    public static readonly Project Wedding = Build(new Project
    {
        Title = "Maya & Theo wedding", FileName = "Maya and Theo highlight.chproj", Kind = "Wedding", Color = Violet, Fps = 24,
        SkyTop = "#4B6584", SkyBottom = "#F8D8C8", Hills = "#3F5A4A", Caption = "Maya & Theo · June 14",
        Shared = true, LastOpened = DateTime.Now.AddDays(-4), Playhead = 95,
        Description = "A four-minute highlight film from two cameras, with vows audio, a slow-motion first dance and a color grade.",
    }, p =>
    {
        AddMedia(p, ("Cam A ceremony.mov", MediaKind.Video, 1840, "4K · 24 fps", Violet), ("Cam B ceremony.mov", MediaKind.Video, 1795, "4K · 24 fps", Iris),
              ("Getting ready.mov", MediaKind.Video, 620, "4K · 24 fps", Rose), ("First dance 120fps.mov", MediaKind.Video, 210, "1080p · 120 fps", Mango),
              ("Vows (lav).wav", MediaKind.Audio, 300, "48 kHz · mono", Forest), ("Golden Hour (licensed).wav", MediaKind.Audio, 245, "48 kHz · stereo", Teal),
              ("Title card", MediaKind.Title, 6, "Title", Slate));
        AddTrack(p, "V2", false, ("Maya & Theo · June 14", 2, 7, Slate), ("Cam B ceremony.mov", 74, 22, Iris), ("Cam B ceremony.mov", 150, 16, Iris));
        AddTrack(p, "V1", false, ("Getting ready.mov", 0, 38, Rose), ("Cam A ceremony.mov", 38, 76, Violet), ("Cam A ceremony.mov", 114, 52, Violet),
              ("First dance 120fps.mov", 166, 48, Mango), ("Getting ready.mov", 214, 26, Rose));
        AddTrack(p, "A1", true, ("Vows (lav).wav", 40, 70, Forest), ("Vows (lav).wav", 120, 40, Forest));
        AddTrack(p, "A2", true, ("Golden Hour (licensed).wav", 0, 240, Teal));
        p.Markers.AddRange([(38, "Ceremony"), (166, "First dance")]);
    });

    public static readonly Project[] All = [RoadTrip, Harbor, MorningShort, Wedding];

    /// <summary>Most recently opened first.</summary>
    public static IEnumerable<Project> Recent => All.OrderByDescending(p => p.LastOpened);

    private static Project Build(Project p, Action<Project> fill)
    {
        fill(p);
        return p;
    }

    private static void AddMedia(Project p, params (string Name, MediaKind Kind, double Duration, string Format, string Color)[] items)
    {
        foreach (var m in items) p.Media.Add(new MediaItem { Name = m.Name, Kind = m.Kind, Duration = m.Duration, Format = m.Format, Color = m.Color });
    }

    private static void AddTrack(Project p, string name, bool audio, params (string Name, double Start, double Duration, string Color)[] clips)
    {
        var t = new Track { Name = name, IsAudio = audio };
        foreach (var c in clips) t.Clips.Add(new Clip { Name = c.Name, Start = c.Start, Duration = c.Duration, Color = c.Color });
        p.Tracks.Add(t);
    }
}
