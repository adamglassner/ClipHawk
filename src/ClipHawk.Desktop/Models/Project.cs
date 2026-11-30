namespace ClipHawk.Models;

/// <summary>What kind of footage a clip or bin item is.</summary>
public enum MediaKind { Video, Audio, Image, Title }

/// <summary>A file in the project's media bin.</summary>
public sealed class MediaItem
{
    public required string Name { get; init; }
    public required MediaKind Kind { get; init; }
    /// <summary>Length in seconds (images and titles: their default length).</summary>
    public double Duration { get; init; }
    public string Format { get; init; } = "";
    /// <summary>Thumbnail tint (hex).</summary>
    public string Color { get; init; } = "#6D3FE0";

    public string Glyph => Kind switch
    {
        MediaKind.Audio => Ic.Music,
        MediaKind.Image => Ic.Image,
        MediaKind.Title => Ic.Text,
        _ => Ic.VideoClip,
    };
}

/// <summary>A piece of media placed on a track.</summary>
public sealed class Clip
{
    public required string Name { get; init; }
    /// <summary>Where it starts on the timeline, in seconds.</summary>
    public double Start { get; init; }
    public double Duration { get; init; }
    public string Color { get; init; } = "#6D3FE0";
    public double End => Start + Duration;
}

/// <summary>A video (V1, V2…) or audio (A1, A2…) track.</summary>
public sealed class Track
{
    public required string Name { get; init; }
    public bool IsAudio { get; init; }
    public List<Clip> Clips { get; } = [];
}

/// <summary>A sequence on the timeline, with its media bin. The shell only shows these; editing is coming soon.</summary>
public sealed class Project
{
    public required string Title { get; init; }
    public required string FileName { get; init; }
    /// <summary>"YouTube", "Short", "Wedding" or "Ad", used by the Projects filters.</summary>
    public required string Kind { get; init; }
    public int Width { get; init; } = 1920;
    public int Height { get; init; } = 1080;
    public double Fps { get; init; } = 30;
    public string Color { get; init; } = "#6D3FE0";
    /// <summary>Sky colors (top, bottom) and the hills of the still frame drawn for previews and the Program monitor.</summary>
    public string SkyTop { get; init; } = "#2B1B5A";
    public string SkyBottom { get; init; } = "#FF9E6B";
    public string Hills { get; init; } = "#24123F";
    /// <summary>Title shown over the still frame.</summary>
    public string Caption { get; init; } = "";
    public bool Starred { get; init; }
    public bool Shared { get; init; }
    public DateTime LastOpened { get; init; }
    public string Description { get; init; } = "";
    /// <summary>Where the playhead sits when the project opens, in seconds.</summary>
    public double Playhead { get; init; }
    public List<MediaItem> Media { get; } = [];
    public List<Track> Tracks { get; } = [];
    public List<(double Time, string Name)> Markers { get; } = [];

    public IEnumerable<Track> VideoTracks => Tracks.Where(t => !t.IsAudio);
    public IEnumerable<Track> AudioTracks => Tracks.Where(t => t.IsAudio);
    public int ClipCount => Tracks.Sum(t => t.Clips.Count);
    public double Duration => Tracks.SelectMany(t => t.Clips).Select(c => c.End).DefaultIfEmpty(0).Max();
    public bool Vertical => Height > Width;

    public string SizeText => $"{Width} × {Height}";
    public string FormatText => $"{SizeText} · {Fps:0.##} fps";
    public string DurationText => Timecode.Short(Duration);
    public string ClipsText => ClipCount == 1 ? "1 clip" : $"{ClipCount} clips";
}

public static class Timecode
{
    /// <summary>"00:01:23:14" (hours, minutes, seconds, frames), like Premiere's timecode.</summary>
    public static string Full(double seconds, double fps)
    {
        if (seconds < 0) seconds = 0;
        int frames = (int)Math.Round((seconds - Math.Floor(seconds)) * fps);
        int whole = (int)Math.Floor(seconds);
        if (frames >= (int)Math.Round(fps)) { frames = 0; whole++; }
        return $"{whole / 3600:00}:{whole / 60 % 60:00}:{whole % 60:00}:{frames:00}";
    }

    /// <summary>"1:23" or "1:02:03".</summary>
    public static string Short(double seconds)
    {
        int s = (int)Math.Round(Math.Max(0, seconds));
        return s >= 3600 ? $"{s / 3600}:{s / 60 % 60:00}:{s % 60:00}" : $"{s / 60}:{s % 60:00}";
    }
}

public static class When
{
    public static string Ago(DateTime d)
    {
        var span = DateTime.Now - d;
        if (span.TotalMinutes < 1) return "Just now";
        if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes} min ago";
        if (d.Date == DateTime.Today) return "Today, " + d.ToString("h:mm tt");
        if (d.Date == DateTime.Today.AddDays(-1)) return "Yesterday, " + d.ToString("h:mm tt");
        if (span.TotalDays < 7) return d.ToString("dddd, h:mm tt");
        return d.Year == DateTime.Today.Year ? d.ToString("MMM d") : d.ToString("MMM d, yyyy");
    }
}
