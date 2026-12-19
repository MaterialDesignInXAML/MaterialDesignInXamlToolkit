using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Automation.Peers;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using MaterialDesign3Demo;
using MaterialDesign3Demo.Domain;
using MaterialDesignThemes.Wpf;

namespace MaterialDesign3.Demo.VisualTests;

internal static class Program
{
    private const int Width = 1100;
    private const int Height = 800;

    [STAThread]
    private static int Main(string[] args)
    {
        int[] scales = [100, 125, 150, 175, 200];
        if (args.Length is < 2 or > 3 || args[0] is not ("record" or "verify") ||
            (args.Length == 3 && !scales.Any(scale => scale.ToString() == args[2])))
        {
            Console.Error.WriteLine("Usage: record|verify <baseline-directory> [percent]");
            return 2;
        }

        bool record = args[0] == "record";
        string folder = Path.GetFullPath(args[1]);
        if (!record && !Directory.Exists(folder))
        {
            Console.Error.WriteLine($"Baseline directory does not exist: {folder}");
            return 2;
        }
        if (record && Directory.Exists(folder) && Directory.EnumerateFileSystemEntries(folder).Any())
            throw new IOException("Record to an empty directory to protect existing baselines.");
        if (record) Directory.CreateDirectory(folder);
        var app = new App();
        app.InitializeComponent();
        ShowMeTheXAML.XamlDisplay.Init(typeof(MaterialDesignDemo.Shared.IMaterialDesignDemoSharedAssemblyMarker).Assembly);
        SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext());
        // A transparent HWND can still hover over a row under the user's pointer.
        var main = new MainWindow
        {
            Width = Width, Height = Height, WindowStartupLocation = WindowStartupLocation.Manual,
            Left = -10000, Top = -10000, ShowActivated = false, ShowInTaskbar = false,
            Opacity = 0, IsHitTestVisible = false
        };
        TransitionAssist.SetDisableTransitions(main, true);
        main.Show();
        try
        {
            return Run(main, folder, record, args.Length == 3 ? [int.Parse(args[2])] : scales);
        }
        finally
        {
            main.Close();
        }
    }

    private static int Run(MainWindow main, string folder, bool record, int[] scales)
    {
        var root = (FrameworkElement)main.Content;
        var pages = (MainWindowViewModel)main.DataContext;
        var view = (ScrollViewer)main.FindName("MainScrollViewer");
        var palette = new PaletteHelper();
        var theme = palette.GetTheme();
        var expected = new HashSet<string>();
        int errors = 0;
        foreach (int percent in scales)
        {
            SetDpi(main, percent);
            foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
            {
                theme.SetBaseTheme(mode);
                palette.SetTheme(theme);
                CheckShell(main);
                foreach (var item in pages.DemoItems.ToArray())
                {
                    pages.NavigateTo(item.Name);
                    view.ScrollToTop();
                    Layout(main);
                    if (pages.SelectedItem != item || view.ViewportWidth <= 0)
                        throw new InvalidOperationException($"Could not display {item.Name}");
                    string id = $"{percent}-{mode}-{string.Concat(item.Name.Split(Path.GetInvalidFileNameChars()))}";
                    if (!expected.Add(id + ".png")) throw new InvalidOperationException($"Duplicate page {id}");
                    var image = Capture(root, percent);
                    string file = Path.Combine(folder, id + ".png");
                    if (record) Save(image, file);
                    else if (!File.Exists(file) || !Matches(image, file))
                    {
                        Console.Error.WriteLine($"Missing or changed: {id}");
                        Directory.CreateDirectory(Path.Combine(folder, "actual"));
                        Save(image, Path.Combine(folder, "actual", id + ".png"));
                        errors++;
                    }
                }
                Console.WriteLine($"{mode} {percent}% complete. {expected.Count} images, {errors} differences.");
            }
        }

        string pattern = scales.Length == 1 ? $"{scales[0]}-*.png" : "*.png";
        foreach (string file in Directory.EnumerateFiles(folder, pattern))
            if (!expected.Contains(Path.GetFileName(file)))
            {
                Console.Error.WriteLine($"Unexpected baseline: {file}");
                errors++;
            }
        return errors == 0 ? 0 : 1;
    }

    private static void Layout(Window main)
    {
        main.Dispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);
        main.UpdateLayout();
    }

    private static void CheckShell(MainWindow main)
    {
        foreach (int width in new[] { 540, 1280, Width })
        {
            main.Width = width;
            Layout(main);
            bool Visible(string name) => ((FrameworkElement)main.FindName(name)).IsVisible;
            if (Visible("NavBar") != (width < 600) || Visible("NavRail") != (width is >= 600 and < 1200))
                throw new InvalidOperationException($"Incorrect navigation layout at {width} DIP");
            foreach (string name in new[] { "MenuToggleButton", "DarkModeToggleButton", "NotificationsButton" })
            {
                if (name == "MenuToggleButton" && width >= 1200) continue;
                var button = (ButtonBase)main.FindName(name);
                var peer = UIElementAutomationPeer.CreatePeerForElement(button);
                var bounds = button.TransformToAncestor(main).TransformBounds(new Rect(button.RenderSize));
                if (!button.IsVisible || !button.IsTabStop || !button.Focusable || string.IsNullOrWhiteSpace(peer?.GetName()) ||
                    bounds.Left < 0 || bounds.Right > main.ActualWidth || bounds.Width < 47 || bounds.Height < 47)
                    throw new InvalidOperationException($"Inaccessible {name} at {width} DIP: {bounds}");
            }
        }
    }

    [DllImport("user32.dll", EntryPoint = "SendMessageW")]
    private static extern IntPtr SendMessage(IntPtr hwnd, uint message, IntPtr wParam, ref RectPixels rect);
    private record struct RectPixels(int Left, int Top, int Right, int Bottom);

    private static void SetDpi(Window main, int percent)
    {
        // Exercise WPF's per-monitor scaling on this hidden HWND only. Verify the actual layout DPI.
        int dpi = 96 * percent / 100;
        var bounds = new RectPixels(-10000, -10000, -10000 + Width * percent / 100, -10000 + Height * percent / 100);
        SendMessage(new WindowInteropHelper(main).Handle, 0x02E0, (dpi << 16) | dpi, ref bounds);
        Layout(main);
        if (Math.Abs(VisualTreeHelper.GetDpi(main).PixelsPerInchX - dpi) > 0.01)
            throw new InvalidOperationException($"WPF did not accept {dpi} DPI.");
    }

    private static BitmapSource Capture(FrameworkElement root, int percent)
    {
        double dpi = 96d * percent / 100;
        var bitmap = new RenderTargetBitmap(Width * percent / 100, Height * percent / 100, dpi, dpi, PixelFormats.Pbgra32);
        if (Math.Abs(VisualTreeHelper.GetDpi(root).PixelsPerInchX - dpi) > 0.01 ||
            Math.Abs(root.ActualWidth - Width) > 1 || Math.Abs(root.ActualHeight - Height) > 1)
            throw new InvalidOperationException($"Unexpected viewport {root.RenderSize} at {VisualTreeHelper.GetDpi(root).PixelsPerInchX} DPI.");
        // The window paints the surface behind its transparent content.
        var background = new DrawingVisual();
        using (var drawing = background.RenderOpen())
            drawing.DrawRectangle(Window.GetWindow(root).Background, null, new Rect(0, 0, Width, Height));
        bitmap.Render(background);
        bitmap.Render(root);
        return bitmap;
    }

    private static void Save(BitmapSource image, string file)
    {
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(image));
        using var stream = File.Create(file);
        encoder.Save(stream);
    }

    private static bool Matches(BitmapSource actual, string file)
    {
        using var stream = File.OpenRead(file);
        var baseline = BitmapFrame.Create(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
        if (baseline.PixelWidth != actual.PixelWidth || baseline.PixelHeight != actual.PixelHeight) return false;
        int stride = actual.PixelWidth * 4;
        var before = new byte[stride * actual.PixelHeight];
        var after = new byte[before.Length];
        new FormatConvertedBitmap(baseline, PixelFormats.Pbgra32, null, 0).CopyPixels(before, stride, 0);
        actual.CopyPixels(after, stride, 0);
        int different = 0;
        for (int i = 0; i < before.Length; i += 4)
        {
            if (Math.Abs(before[i] - after[i]) + Math.Abs(before[i + 1] - after[i + 1]) +
                Math.Abs(before[i + 2] - after[i + 2]) + Math.Abs(before[i + 3] - after[i + 3]) > 36)
                different++;
        }
        // Allow minor rasterization variation and live content such as clocks.
        return different <= actual.PixelWidth * actual.PixelHeight * 0.005;
    }
}
