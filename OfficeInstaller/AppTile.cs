using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace OfficeInstaller;

/// <summary>Office-style app tile (own drawing: gradient square, darker letter block, text lines).</summary>
public class AppTile : Border
{
    private string letter = "W"; private double size = 42; private Color c1 = Colors.SteelBlue, c2 = Colors.Navy;
    public string Letter { get => letter; set { letter = value; Rebuild(); } }
    public double Size { get => size; set { size = value; Rebuild(); } }
    public Color C1 { get => c1; set { c1 = value; Rebuild(); } }
    public Color C2 { get => c2; set { c2 = value; Rebuild(); } }

    private void Rebuild()
    {
        Width = Height = size; CornerRadius = new CornerRadius(size * 0.22);
        Background = new LinearGradientBrush(c1, c2, new Point(0, 0), new Point(1, 1));
        Effect = new System.Windows.Media.Effects.DropShadowEffect { Color = c2, BlurRadius = 8, ShadowDepth = 2, Opacity = 0.35 };
        var g = new Grid();
        var lines = new StackPanel { HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, size * 0.1, 0) };
        for (int i = 0; i < 3; i++) lines.Children.Add(new Rectangle { Width = size * 0.3, Height = size * 0.07, Margin = new Thickness(0, size * 0.04, 0, size * 0.04), Fill = Brushes.White, Opacity = 0.45, RadiusX = 2, RadiusY = 2 });
        g.Children.Add(lines);
        var block = new Border { Width = size * 0.56, Height = size * 0.56, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(size * 0.1, 0, 0, 0), CornerRadius = new CornerRadius(size * 0.1), Background = new SolidColorBrush(c2) };
        var lt = new TextBlock { Text = letter, Foreground = Brushes.White, FontSize = size * 0.38, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }; lt.SetResourceReference(TextBlock.FontFamilyProperty, "FontButton"); block.Child = lt;
        g.Children.Add(block);
        Child = g;
    }
    public AppTile() { Rebuild(); }
}
