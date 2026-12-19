using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Windows.Media;
using MaterialDesign3Demo.Domain;
using MaterialDesignThemes.Wpf;

namespace MaterialDesign3Demo;

public partial class MainWindow
{
    public static Snackbar Snackbar = new();
    private enum NavigationLayout { BottomBar, Rail, Drawer }
    private NavigationLayout? _layout;
    private bool _wideDrawerOpen = true;

    public MainWindow()
    {
        InitializeComponent();

        App app = (App)Application.Current;
        DataContext = new MainWindowViewModel(MainSnackbar.MessageQueue!, app.StartupPage);

        var paletteHelper = new PaletteHelper();
        switch (app.InitialTheme)
        {
            case BaseTheme.Dark:
                ModifyTheme(true);
                break;
            case BaseTheme.Light:
                ModifyTheme(false);
                break;
        }

        if (app.InitialFlowDirection == FlowDirection.RightToLeft)
        {
            FlowDirectionToggleButton.IsChecked = true;
            FlowDirection = FlowDirection.RightToLeft;
        }

        DarkModeToggleButton.IsChecked = paletteHelper.GetTheme().GetBaseTheme() == BaseTheme.Dark;

        if (paletteHelper.GetThemeManager() is { } themeManager)
        {
            themeManager.ThemeChanged += (_, e)
                => DarkModeToggleButton.IsChecked = e.NewTheme?.GetBaseTheme() == BaseTheme.Dark;
        }

        Snackbar = MainSnackbar;
        ApplySystemContrast(SystemParameters.HighContrast);
        UpdateMotionPreference();
        SystemParameters.StaticPropertyChanged += OnSystemParametersChanged;
        Closed += (_, _) => SystemParameters.StaticPropertyChanged -= OnSystemParametersChanged;
    }

    private readonly ResourceDictionary _contrastResources = new();

    private void ReduceMotion_Click(object sender, RoutedEventArgs e)
    {
        _reduceMotion = ReduceMotion.IsChecked == true;
        UpdateMotionPreference();
    }

    private bool _reduceMotion;

    private void UpdateMotionPreference()
    {
        bool systemAllowsMotion = SystemParameters.ClientAreaAnimation;
        ReduceMotion.IsEnabled = systemAllowsMotion;
        ReduceMotion.IsChecked = !systemAllowsMotion || _reduceMotion;
        TransitionAssist.SetDisableTransitions(this, ReduceMotion.IsChecked == true);
    }

    private void OnSystemParametersChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SystemParameters.ClientAreaAnimation))
            UpdateMotionPreference();
        if (e.PropertyName == nameof(SystemParameters.HighContrast))
            ApplySystemContrast(SystemParameters.HighContrast);
    }

    // Keep Windows contrast colors local to this window. Removing the overlay restores
    // the latest dynamic scheme even if the user changed it while contrast mode was on.
    internal void ApplySystemContrast(bool enabled)
    {
        Resources.MergedDictionaries.Remove(_contrastResources);
        if (!enabled) return;

        void Map(Brush brush, params string[] roles)
        {
            foreach (string role in roles)
                _contrastResources["MaterialDesign3.Brush." + role] = brush;
        }

        Map(SystemColors.WindowBrush, "Surface", "SurfaceContainer", "SurfaceContainerHighest", "InverseOnSurface");
        Map(SystemColors.WindowTextBrush, "OnSurface", "OnSurfaceVariant", "Outline", "OutlineVariant", "InverseSurface");
        Map(SystemColors.GrayTextBrush, "OnSurfaceDisabled");
        Map(SystemColors.HighlightBrush, "Primary", "Secondary", "Tertiary", "Error", "ErrorContainer", "SuccessContainer", "WarningContainer");
        Map(SystemColors.HighlightTextBrush, "OnPrimary", "OnSecondary", "OnTertiary", "OnError", "OnErrorContainer", "OnSuccessContainer", "OnWarningContainer");
        foreach (string role in new[] { "Primary", "Secondary", "Tertiary" })
        {
            _contrastResources[$"MaterialDesign.Brush.{role}.Container"] = SystemColors.HighlightBrush;
            _contrastResources[$"MaterialDesign.Brush.{role}.Container.Foreground"] = SystemColors.HighlightTextBrush;
        }
        _contrastResources["MaterialDesign.Brush.Surface.ContainerLow"] = SystemColors.WindowBrush;
        _contrastResources["MaterialDesign.Brush.Surface.ContainerHigh"] = SystemColors.WindowBrush;
        Resources.MergedDictionaries.Add(_contrastResources);
    }

    private void OnDestinationClick(object sender, MouseButtonEventArgs e)
    {
        if (NavDrawer.OpenMode == DrawerHostOpenMode.Modal && e.OriginalSource is DependencyObject source &&
            ItemsControl.ContainerFromElement(DemoItemsListBox, source) is ListBoxItem)
            CloseDrawer();
    }

    private void OnDrawerKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            CloseDrawer();
            e.Handled = true;
        }
        else if (e.Key == Key.Enter && DemoItemsSearchBox.IsKeyboardFocusWithin && DemoItemsListBox.Items.Count > 0)
        {
            DemoItemsListBox.SelectedIndex = 0;
            if (NavDrawer.OpenMode == DrawerHostOpenMode.Modal)
                CloseDrawer();
            else
                DemoItemsListBox.Focus();
            e.Handled = true;
        }
        else if (e.Key == Key.Enter && DemoItemsListBox.IsKeyboardFocusWithin && NavDrawer.OpenMode == DrawerHostOpenMode.Modal)
        {
            CloseDrawer();
            e.Handled = true;
        }
    }

    private void OpenNotifications(object sender, RoutedEventArgs e)
    {
        NotificationPanel.Visibility = Visibility.Visible;
        CloseNotifications.Focus();
    }

    private void OpenSettingsPage(object sender, RoutedEventArgs e)
    {
        SettingsPopup.IsPopupOpen = false;
        if (DataContext is MainWindowViewModel shell && sender is Button { Content: string page })
            shell.NavigateTo(page);
    }
    private void OnCopy(object sender, ExecutedRoutedEventArgs e)
    {
        if (e.Parameter is string stringValue)
        {
            try
            {
                Clipboard.SetDataObject(stringValue);
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex.ToString());
            }
        }
    }

    internal void BrowseComponents()
    {
        if (_layout == NavigationLayout.Drawer)
            _wideDrawerOpen = true;
        MenuToggleButton.IsChecked = true;
        UpdateNavigation();
        Dispatcher.InvokeAsync(() =>
        {
            if (NavDrawer.IsLeftDrawerOpen)
                DemoItemsSearchBox.Focus();
        }, System.Windows.Threading.DispatcherPriority.Input);
    }

    private void MenuToggleButton_OnClick(object sender, RoutedEventArgs e) => BrowseComponents();

    private void CloseDrawer()
    {
        if (_layout == NavigationLayout.Drawer)
            _wideDrawerOpen = false;
        MenuToggleButton.IsChecked = false;
        UpdateNavigation();
        MenuToggleButton.Focus();
    }

    private void MenuDarkModeButton_Click(object sender, RoutedEventArgs e)
        => ModifyTheme(DarkModeToggleButton.IsChecked == true);

    private void FlowDirectionButton_Click(object sender, RoutedEventArgs e)
        => FlowDirection = FlowDirectionToggleButton.IsChecked.GetValueOrDefault(false)
            ? FlowDirection.RightToLeft
            : FlowDirection.LeftToRight;

    private static void ModifyTheme(bool isDarkTheme)
    {
        var paletteHelper = new PaletteHelper();
        var theme = paletteHelper.GetTheme();

        theme.SetBaseTheme(isDarkTheme ? BaseTheme.Dark : BaseTheme.Light);
        paletteHelper.SetTheme(theme);
    }

    private void OnSelectedItemChanged(object sender, DependencyPropertyChangedEventArgs e)
        => MainScrollViewer.ScrollToHome();

    private void GitHubButton_OnClick(object sender, RoutedEventArgs e)
        => Link.OpenInBrowser(ConfigurationManager.AppSettings["GitHub"]);

    private void Minimize_Click(object sender, RoutedEventArgs e) => SystemCommands.MinimizeWindow(this);

    private void MaximizeRestore_Click(object sender, RoutedEventArgs e)
    {
        if (WindowState == WindowState.Maximized)
            SystemCommands.RestoreWindow(this);
        else
            SystemCommands.MaximizeWindow(this);
    }

    private void Close_Click(object sender, RoutedEventArgs e) => SystemCommands.CloseWindow(this);

    private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (!e.WidthChanged) return;
        HistoryButtons.Visibility = e.NewSize.Width < 680 ? Visibility.Collapsed : Visibility.Visible;
        var next = e.NewSize.Width switch
        {
            < 600 => NavigationLayout.BottomBar,
            < 1200 => NavigationLayout.Rail,
            _ => NavigationLayout.Drawer
        };
        if (next == _layout) return;

        bool restoreFocus = NavigationPane.IsKeyboardFocusWithin || NavRail.IsKeyboardFocusWithin ||
                            NavBar.IsKeyboardFocusWithin || MenuToggleButton.IsKeyboardFocused || HistoryButtons.IsKeyboardFocusWithin;
        bool wide = next == NavigationLayout.Drawer;
        _layout = next;
        NavDrawer.OpenMode = wide ? DrawerHostOpenMode.Standard : DrawerHostOpenMode.Modal;
        KeyboardNavigation.SetTabNavigation(NavigationPane, wide ? KeyboardNavigationMode.Continue : KeyboardNavigationMode.Cycle);
        // The toggle owns the two-way binding. Setting IsLeftDrawerOpen directly removes it.
        MenuToggleButton.IsChecked = wide && _wideDrawerOpen;
        UpdateNavigation();
        if (restoreFocus)
        {
            if (MenuToggleButton.IsVisible)
                MenuToggleButton.Focus();
            else
                DemoItemsSearchBox.Focus();
        }
    }

    private void UpdateNavigation()
    {
        bool compact = _layout == NavigationLayout.BottomBar;
        bool pinned = _layout == NavigationLayout.Drawer && _wideDrawerOpen;
        NavBar.Visibility = compact ? Visibility.Visible : Visibility.Collapsed;
        NavRail.Visibility = compact || pinned ? Visibility.Collapsed : Visibility.Visible;
        MenuToggleButton.Visibility = pinned ? Visibility.Collapsed : Visibility.Visible;
        DrawerFAB.Visibility = compact || pinned ? Visibility.Visible : Visibility.Collapsed;
    }

    private void MenuOpen_Click(object sender, RoutedEventArgs e) => CloseDrawer();

    private void CloseNotificationPanel_Click(object sender, RoutedEventArgs e)
    {
        NotificationPanel.Visibility = Visibility.Collapsed;
        NotificationsButton.Focus();
    }

    private void OnNotificationKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Escape) return;
        CloseNotificationPanel_Click(sender, e);
        e.Handled = true;
    }
}
