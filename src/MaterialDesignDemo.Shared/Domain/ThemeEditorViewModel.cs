using System.IO;
using System.Windows.Media;
using System.Xml;
using System.Xml.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaterialDesignThemes.Wpf;
using Microsoft.Win32;

namespace MaterialDesignDemo.Shared.Domain;

public partial class ThemeEditorViewModel : ObservableObject
{
    private const string BrushPrefix = "MaterialDesign.Brush.";
    private const string FileFilter = "Theme resource dictionary|*.xaml";

    private static readonly XNamespace Presentation = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
    private static readonly XNamespace Xaml = "http://schemas.microsoft.com/winfx/2006/xaml";

    private readonly PaletteHelper _paletteHelper = new();
    private readonly ISnackbarMessageQueue? _snackbarMessageQueue;

    // Both are merged last into the application resources, so their brushes win over the ones of the active theme.
    // The user's own changes are kept apart from the example, so they survive when it switches between light and dark.
    private ResourceDictionary _example = [];
    private ResourceDictionary _overrides = [];
    private bool _isRefreshing;

    public ThemeEditorViewModel(ISnackbarMessageQueue? snackbarMessageQueue)
    {
        _snackbarMessageQueue = snackbarMessageQueue;

        ResourceDictionary theme = Application.Current.Resources.MergedDictionaries.First(x => x is IMaterialDesignThemeDictionary);
        Brushes = [.. theme.Keys.OfType<string>()
            .Where(key => key.StartsWith(BrushPrefix, StringComparison.Ordinal))
            .OrderBy(key => key, StringComparer.Ordinal)
            .Select(key => new ThemeBrush(key, key.Substring(BrushPrefix.Length)))];
        Application.Current.Resources.MergedDictionaries.Add(_example);
        Application.Current.Resources.MergedDictionaries.Add(_overrides);
        Refresh();
        SelectedBrush = Brushes.First(x => x.Name == "Primary");

        foreach (ThemeBrush brush in Brushes)
        {
            brush.PropertyChanged += (_, e) =>
            {
                if (!_isRefreshing && e.PropertyName == nameof(ThemeBrush.Color))
                {
                    Override(brush);
                }
            };
        }

        if (_paletteHelper.GetThemeManager() is { } themeManager)
        {
            themeManager.ThemeChanged += (_, _) => OnThemeChanged();
        }
    }

    public IReadOnlyList<ThemeBrush> Brushes { get; }

    public string ShadcnLightXaml { get; } = ReadThemeXaml("Shadcn.Light");

    public string ShadcnDarkXaml { get; } = ReadThemeXaml("Shadcn.Dark");

    [ObservableProperty]
    public partial ThemeBrush? SelectedBrush { get; set; }

    [RelayCommand]
    private void LoadGitHub() => SetBrushes(new ResourceDictionary { Source = GetGitHubSource() }, []);

    [RelayCommand]
    private Task ShowShadcn() => DialogHost.Show(new ShadcnShowcase { DataContext = this }, "RootDialog");

    [RelayCommand]
    private void Reset() => SetBrushes([], []);

    [RelayCommand]
    private void OpenFile()
    {
        var dialog = new OpenFileDialog { Filter = FileFilter };
        if (dialog.ShowDialog() != true) return;

        try
        {
            Open(dialog.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or XmlException or FormatException)
        {
            _snackbarMessageQueue?.Enqueue($"Could not open the theme: {ex.Message}");
        }
    }

    [RelayCommand]
    private void SaveFile()
    {
        var dialog = new SaveFileDialog { Filter = FileFilter, FileName = "CustomTheme.xaml" };
        if (dialog.ShowDialog() != true) return;

        try
        {
            Save(dialog.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _snackbarMessageQueue?.Enqueue($"Could not save the theme: {ex.Message}");
        }
    }

    public void Open(string path)
    {
        ResourceDictionary theme = [];
        foreach (XElement element in XDocument.Load(path).Descendants(Presentation + nameof(SolidColorBrush)))
        {
            if (element.Attribute(Xaml + "Key")?.Value is { } key &&
                element.Attribute(nameof(SolidColorBrush.Color))?.Value is { } color &&
                Brushes.Any(x => x.Key == key))
            {
                theme[key] = CreateBrush((Color)ColorConverter.ConvertFromString(color));
            }
        }

        if (theme.Count == 0) throw new FormatException("The file contains no theme brushes.");
        SetBrushes([], theme);
    }

    public void Save(string path)
        => new XElement(Presentation + nameof(ResourceDictionary),
            new XAttribute(XNamespace.Xmlns + "x", Xaml),
            Brushes.Where(x => _example.Contains(x.Key) || _overrides.Contains(x.Key)).Select(x =>
                new XElement(Presentation + nameof(SolidColorBrush),
                    new XAttribute(Xaml + "Key", x.Key),
                    new XAttribute(nameof(SolidColorBrush.Color), x.Color))))
            .Save(path);

    private void Override(ThemeBrush brush)
    {
        _overrides[brush.Key] = CreateBrush(brush.Color);
        NotifyThemeChanged();
    }

    private void SetBrushes(ResourceDictionary example, ResourceDictionary overrides)
    {
        var dictionaries = Application.Current.Resources.MergedDictionaries;
        dictionaries.Remove(_example);
        dictionaries.Remove(_overrides);
        dictionaries.Add(_example = example);
        dictionaries.Add(_overrides = overrides);
        NotifyThemeChanged();
    }

    private void OnThemeChanged()
    {
        if (_example.Source is { } current && GetGitHubSource() is var source && source != current)
        {
            var dictionaries = Application.Current.Resources.MergedDictionaries;
            int index = dictionaries.IndexOf(_example);
            dictionaries[index] = _example = new ResourceDictionary { Source = source };
        }
        Refresh();
    }

    private Uri GetGitHubSource()
        => new($"pack://application:,,,/MaterialDesignDemo.Shared;component/Themes/GitHub.{_paletteHelper.GetTheme().GetBaseTheme()}.xaml");

    // Re-applying the unchanged theme re-evaluates the obsolete brush names and raises ThemeChanged, which refreshes the list.
    private void NotifyThemeChanged() => _paletteHelper.SetTheme(_paletteHelper.GetTheme());

    private void Refresh()
    {
        _isRefreshing = true;
        foreach (ThemeBrush brush in Brushes)
        {
            brush.Color = ((SolidColorBrush)Application.Current.FindResource(brush.Key)).Color;
        }
        _isRefreshing = false;
    }

    private static string ReadThemeXaml(string name)
    {
        using StreamReader reader = new(Application.GetResourceStream(
            new Uri($"pack://application:,,,/MaterialDesignDemo.Shared;component/Themes/{name}.xaml")).Stream);
        return reader.ReadToEnd();
    }

    private static SolidColorBrush CreateBrush(Color color)
    {
        SolidColorBrush brush = new(color);
        brush.Freeze();
        return brush;
    }
}

public partial class ThemeBrush(string key, string name) : ObservableObject
{
    public string Key { get; } = key;

    public string Name { get; } = name;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(OpaqueColor))]
    public partial Color Color { get; set; }

    /// <summary>The ColorPicker has no alpha channel, so it edits this and the transparency of the brush is kept.</summary>
    public Color OpaqueColor
    {
        get => System.Windows.Media.Color.FromRgb(Color.R, Color.G, Color.B);
        set => Color = System.Windows.Media.Color.FromArgb(Color.A, value.R, value.G, value.B);
    }
}
