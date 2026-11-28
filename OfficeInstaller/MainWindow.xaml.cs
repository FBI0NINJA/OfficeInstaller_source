using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace OfficeInstaller;

public partial class MainWindow : Window
{
    private readonly AppConfig cfg;
    private string lang;
    private bool loading = true;

    public MainWindow()
    {
        InitializeComponent();
        cfg = AppConfig.Load();
        lang = cfg.defaultLanguage;
        ApplyColors();
        LoadPhoto();
        foreach (var v in cfg.versions) VersionBox.Items.Add(v.name);
        VersionBox.SelectedIndex = 0;
        foreach (var l in cfg.languages) OfficeLangBox.Items.Add(l);
        OfficeLangBox.SelectedIndex = 0;
        UiLangBox.Items.Add("English"); UiLangBox.Items.Add("العربية");
        UiLangBox.SelectedIndex = lang == "ar" ? 1 : 0;
        loading = false;
        ApplyLanguage();
        ShowPage(0);
    }

    /// <summary>Colours come from Config/appsettings.json ("colors").</summary>
    private void ApplyColors()
    {
        foreach (var kv in cfg.colors)
        {
            try { Application.Current.Resources[kv.Key] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(kv.Value)); } catch { }
        }
    }

    /// <summary>Photo: replace Assets/profile.png (or change "photoPath" in the config).</summary>
    private void LoadPhoto()
    {
        try
        {
            string p = cfg.photoPath;
            if (!Path.IsPathRooted(p)) p = Path.Combine(AppContext.BaseDirectory, p);
            if (!File.Exists(p)) return;
            var bi = new BitmapImage(); bi.BeginInit(); bi.CacheOption = BitmapCacheOption.OnLoad; bi.UriSource = new Uri(p); bi.EndInit();
            PhotoBrush.ImageSource = bi;
        }
        catch { }
    }

    private void ApplyLanguage()
    {
        ApplyFonts();
        FlowDirection = lang == "ar" ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        Title = cfg.T(lang, "windowTitle");
        Walk(this);
        DlDesc.Visibility = string.IsNullOrWhiteSpace(DlDesc.Text) ? Visibility.Collapsed : Visibility.Visible;
    }

    // Typography per language. English: Montserrat ExtraBold / Poppins SemiBold / Poppins Bold / Inter / Roboto Bold.
    // Arabic: Cairo ExtraBold / Tajawal Bold / Cairo Bold / Tajawal Regular. Each stack falls back to the other language's font.
    private static FontFamily Stack(string a, string b) =>
        new FontFamily("/OfficeInstaller;component/Fonts/#" + a + ", /OfficeInstaller;component/Fonts/#" + b);

    private void ApplyFonts()
    {
        bool ar = lang == "ar"; var r = Application.Current.Resources;
        r["FontMain"] = ar ? Stack("Cairo ExtraBold", "Montserrat ExtraBold") : Stack("Montserrat ExtraBold", "Cairo ExtraBold");
        r["FontSecondary"] = ar ? Stack("Tajawal Bold", "Poppins SemiBold") : Stack("Poppins SemiBold", "Tajawal Bold");
        r["FontButton"] = ar ? Stack("Cairo Bold", "Poppins Bold") : Stack("Poppins Bold", "Cairo Bold");
        r["FontBody"] = ar ? Stack("Tajawal Regular", "Inter Regular") : Stack("Inter Regular", "Tajawal Regular");
        r["FontNumber"] = Stack("Roboto Bold", "Cairo Bold");
    }

    /// <summary>Every TextBlock whose Tag is a string key gets its text from the config.</summary>
    private void Walk(DependencyObject o)
    {
        if (o is TextBlock tb && tb.Tag is string key && !(o is Button)) tb.Text = cfg.T(lang, key);
        foreach (var child in LogicalTreeHelper.GetChildren(o))
            if (child is DependencyObject d) Walk(d);
    }

    private void ShowPage(int i)
    {
        PageHome.Visibility = i == 0 ? Visibility.Visible : Visibility.Collapsed;
        PageWord.Visibility = i == 1 ? Visibility.Visible : Visibility.Collapsed;
        PageSettings.Visibility = i == 2 ? Visibility.Visible : Visibility.Collapsed;
        PageAbout.Visibility = i == 3 ? Visibility.Visible : Visibility.Collapsed;
        var navs = new[] { NavHome, NavWord, NavSettings, NavAbout };
        for (int k = 0; k < navs.Length; k++)
            navs[k].Background = k == i ? (Brush)FindResource("Accent") : Brushes.Transparent;
    }

    private void TitleBar_Down(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2) Max_Click(sender, e); else if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed) DragMove();
    }
    private void Min_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
    private void Max_Click(object sender, RoutedEventArgs e) => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    private void Close_Click(object sender, RoutedEventArgs e) => Close();

    private void Nav_Click(object sender, RoutedEventArgs e) => ShowPage(int.Parse((string)((Button)sender).Tag));

    private void UiLang_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (loading) return;
        lang = UiLangBox.SelectedIndex == 1 ? "ar" : "en";
        ApplyLanguage();
    }

    private void OpenUrl(string url)
    {
        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
        catch { StatusText.Text = cfg.T(lang, "openFail") + url; }
    }

    // Opens ONLY the official Microsoft page configured for the chosen version. No files are downloaded or bundled.
    private async void Download_Click(object sender, RoutedEventArgs e)
    {
        int i = Math.Max(0, VersionBox.SelectedIndex);
        string url = cfg.versions[i].url;
        StatusText.Text = cfg.T(lang, "opening");
        var spin = new System.Windows.Media.Animation.DoubleAnimation(0, 360, TimeSpan.FromSeconds(0.9)) { RepeatBehavior = System.Windows.Media.Animation.RepeatBehavior.Forever };
        SpinRot.BeginAnimation(RotateTransform.AngleProperty, spin);
        for (int p = 0; p <= 100; p += 10) { Progress.Value = p; await Task.Delay(40); }
        SpinRot.BeginAnimation(RotateTransform.AngleProperty, null);
        OpenUrl(url);
    }

    private void Watch_Click(object sender, RoutedEventArgs e) => OpenConfigured("watchCourse");
    private void Buy_Click(object sender, RoutedEventArgs e) => OpenConfigured("buyKey");

    private void OpenConfigured(string key)
    {
        if (cfg.urls.TryGetValue(key, out var u) && !string.IsNullOrWhiteSpace(u)) OpenUrl(u);
        else MessageBox.Show(cfg.T(lang, "noUrl"), Title, MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
