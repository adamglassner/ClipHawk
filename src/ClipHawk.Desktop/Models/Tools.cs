using InputKey = System.Windows.Input.Key;

namespace ClipHawk.Models;

/// <summary>A tool in the timeline's toolbox. In the shell every tool can be picked, but editing with it is coming soon.</summary>
public sealed class ToolInfo
{
    public required string Key { get; init; }
    public required string Name { get; init; }
    public required string Glyph { get; init; }
    /// <summary>Single-key shortcut, the same as Premiere Pro's (C for the Razor).</summary>
    public InputKey Shortcut { get; init; } = InputKey.None;
    public string Hint { get; init; } = "";

    public string Tooltip => Shortcut == InputKey.None ? $"{Name}\n{Hint}" : $"{Name} ({Shortcut})\n{Hint}";
}

public static class Tools
{
    public static readonly ToolInfo Selection = new() { Key = "select", Name = "Selection", Glyph = Ic.Cursor, Shortcut = InputKey.V, Hint = "Select, move and trim clips." };

    public static readonly IReadOnlyList<ToolInfo> All =
    [
        Selection,
        new() { Key = "track", Name = "Track select forward", Glyph = Ic.SelectAll, Shortcut = InputKey.A, Hint = "Select every clip from the one you click to the end of the track." },
        new() { Key = "ripple", Name = "Ripple edit", Glyph = Ic.Ripple, Shortcut = InputKey.B, Hint = "Trim a clip and move everything after it to close the gap." },
        new() { Key = "roll", Name = "Rolling edit", Glyph = Ic.Slip, Shortcut = InputKey.N, Hint = "Move a cut between two clips without changing the sequence length." },
        new() { Key = "rate", Name = "Rate stretch", Glyph = Ic.Speed, Shortcut = InputKey.R, Hint = "Drag a clip's edge to speed it up or slow it down." },
        new() { Key = "razor", Name = "Razor", Glyph = Ic.Cut, Shortcut = InputKey.C, Hint = "Click a clip to cut it in two at that frame." },
        new() { Key = "slip", Name = "Slip", Glyph = Ic.Split, Shortcut = InputKey.Y, Hint = "Change which part of a clip plays without moving it." },
        new() { Key = "pen", Name = "Pen", Glyph = Ic.Keyframe, Shortcut = InputKey.P, Hint = "Add keyframes for opacity and volume right on the timeline." },
        new() { Key = "hand", Name = "Hand", Glyph = Ic.Hand, Shortcut = InputKey.H, Hint = "Drag to scroll the timeline." },
        new() { Key = "zoom", Name = "Zoom", Glyph = Ic.ZoomIn, Shortcut = InputKey.Z, Hint = "Click to zoom the timeline in, Alt+click to zoom out." },
        new() { Key = "type", Name = "Type", Glyph = Ic.Text, Shortcut = InputKey.T, Hint = "Click the Program monitor to add a title." },
    ];

    public static ToolInfo? Find(string key) => All.FirstOrDefault(t => t.Key == key);
    public static ToolInfo? ForKey(InputKey key) => key == InputKey.None ? null : All.FirstOrDefault(t => t.Shortcut == key);
}
