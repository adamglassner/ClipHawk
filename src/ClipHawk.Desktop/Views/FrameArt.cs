using System.Globalization;
using System.Windows;
using System.Windows.Media;
using ClipHawk.Models;

namespace ClipHawk.Views;

/// <summary>Draws a still frame for a sample project (sky, sun, hills and its title), used for project cards, the media
/// bin and the Program monitor. Real video frames come with playback, which is coming soon.</summary>
public static class FrameArt
{
    public static Color ParseColor(string hex) => (Color)ColorConverter.ConvertFromString(hex);

    public static SolidColorBrush Solid(string hex)
    {
        var b = new SolidColorBrush(ParseColor(hex));
        b.Freeze();
        return b;
    }

    /// <summary>The frame at the project's size, as a vector drawing that stays sharp at any size.</summary>
    public static DrawingImage Frame(Project p, bool caption = true) => Draw(p.Width, p.Height, p.SkyTop, p.SkyBottom, p.Hills, caption ? p.Caption : null);

    /// <summary>A small 16:9 thumbnail tinted with a color, for media bin items and clips.</summary>
    public static DrawingImage Thumb(string colorHex, Project p)
    {
        var c = ParseColor(colorHex);
        string top = Hex(Mix(c, Colors.Black, 0.45)), bottom = Hex(Mix(c, Colors.White, 0.35));
        return Draw(320, 180, top, bottom, p.Hills, null);
    }

    private static DrawingImage Draw(double w, double h, string skyTop, string skyBottom, string hills, string? text)
    {
        var group = new DrawingGroup();
        using (var dc = group.Open())
        {
            var sky = new LinearGradientBrush(ParseColor(skyTop), ParseColor(skyBottom), 90);
            sky.Freeze();
            dc.DrawRectangle(sky, null, new Rect(0, 0, w, h));

            double unit = Math.Min(w, h);
            var sunBrush = new RadialGradientBrush(Color.FromArgb(255, 255, 240, 200), Color.FromArgb(0, 255, 220, 160));
            sunBrush.Freeze();
            dc.DrawEllipse(sunBrush, null, new Point(w * 0.68, h * 0.55), unit * 0.22, unit * 0.22);
            dc.DrawEllipse(Solid("#FFF3D6"), null, new Point(w * 0.68, h * 0.55), unit * 0.08, unit * 0.08);

            var far = Mix(ParseColor(hills), ParseColor(skyBottom), 0.45);
            dc.DrawGeometry(new SolidColorBrush(far), null, Ridge(w, h, 0.62, 0.08, 3));
            dc.DrawGeometry(Solid(hills), null, Ridge(w, h, 0.74, 0.07, 2));

            if (!string.IsNullOrEmpty(text))
            {
                double size = unit * 0.075;
                var ft = new FormattedText(text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
                    new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal), size, Brushes.White, 1.0);
                double x = w * 0.07, y = h * 0.86 - ft.Height;
                var bar = new SolidColorBrush(Color.FromArgb(150, 0, 0, 0));
                bar.Freeze();
                dc.DrawRoundedRectangle(bar, null, new Rect(x - size * 0.45, y - size * 0.25, ft.Width + size * 0.9, ft.Height + size * 0.5), size * 0.25, size * 0.25);
                dc.DrawText(ft, new Point(x, y));
            }
        }
        group.Freeze();
        var img = new DrawingImage(group);
        img.Freeze();
        return img;
    }

    /// <summary>A soft hill line across the frame (baseline and height as fractions of the frame height).</summary>
    private static Geometry Ridge(double w, double h, double baseline, double height, int waves)
    {
        var g = new StreamGeometry();
        using (var ctx = g.Open())
        {
            ctx.BeginFigure(new Point(0, h), true, true);
            const int steps = 48;
            for (int i = 0; i <= steps; i++)
            {
                double t = i / (double)steps;
                double y = h * (baseline - height * Math.Sin(t * Math.PI * waves + baseline * 7) * (0.6 + 0.4 * Math.Cos(t * 5)));
                ctx.LineTo(new Point(w * t, y), true, true);
            }
            ctx.LineTo(new Point(w, h), true, true);
        }
        g.Freeze();
        return g;
    }

    public static Color Mix(Color a, Color b, double t) => Color.FromRgb(
        (byte)(a.R + (b.R - a.R) * t), (byte)(a.G + (b.G - a.G) * t), (byte)(a.B + (b.B - a.B) * t));

    public static string Hex(Color c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}";
}
