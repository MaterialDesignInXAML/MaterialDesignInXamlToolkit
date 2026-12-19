using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Configuration;
using System.Windows.Data;
using CommunityToolkit.Mvvm.Input;
using MaterialColorUtilities;
using MaterialDesignDemo.Shared.Domain;
using MaterialDesignThemes.Wpf;
using MaterialDesignThemes.Wpf.Transitions;

namespace MaterialDesign3Demo.Domain;

public partial class MainWindowViewModel : ViewModelBase
{
    public MainWindowViewModel(ISnackbarMessageQueue snackbarMessageQueue, string? startupPage)
    {
        DemoItems =
        [
          new DemoItem(
                "Home",
                typeof(Home),
                [
                    new DocumentationLink(
                        DocumentationLinkType.Wiki,
                        $"{ConfigurationManager.AppSettings["GitHub"]}/wiki",
                        "WIKI"),
                    DocumentationLink.DemoPageLink<Home>()
                ],
                selectedIcon: PackIconKind.Home,
                unselectedIcon: PackIconKind.HomeOutline),
          .. GenerateDemoItems(snackbarMessageQueue).OrderBy(i => i.Name),
        ];

        MainDemoItems =
        [
            DemoItems.First(x => x.Name == "Home"),
            DemoItems.First(x => x.Name == "Buttons"),
            DemoItems.First(x => x.Name == "Toggles"),
            DemoItems.First(x => x.Name == "Fields"),
            DemoItems.First(x => x.Name == "Pickers")
        ];
        RailDemoItems =
        [
            .. MainDemoItems,
            DemoItems.First(x => x.Name == "Dynamic Color Tool"),
            DemoItems.First(x => x.Name == "Accessibility")
        ];
        SelectedItem = DemoItems.FirstOrDefault(di => string.Equals(di.Name, startupPage, StringComparison.CurrentCultureIgnoreCase)) ?? DemoItems.First();
        _demoItemsView = CollectionViewSource.GetDefaultView(DemoItems);
        _demoItemsView.Filter = DemoItemsFilter;

        HomeCommand = new AnotherCommandImplementation(
            _ =>
            {
                SearchKeyword = string.Empty;
                SelectedIndex = 0;
            });

        MovePrevCommand = new AnotherCommandImplementation(
            _ =>
            {
                if (!string.IsNullOrWhiteSpace(SearchKeyword))
                    SearchKeyword = string.Empty;

                SelectedIndex--;
            },
            _ => SelectedIndex > 0);

        MoveNextCommand = new AnotherCommandImplementation(
           _ =>
           {
               if (!string.IsNullOrWhiteSpace(SearchKeyword))
                   SearchKeyword = string.Empty;

               SelectedIndex++;
           },
           _ => SelectedIndex < DemoItems.Count - 1);

        DismissAllNotificationsCommand = new AnotherCommandImplementation(
            _ => DemoItems[0].DismissAllNotifications(),
            _ => DemoItems[0].Notifications != null);

        AddNewNotificationCommand = new AnotherCommandImplementation(
            _ => DemoItems[0].AddNewNotification());

        AddNewNotificationCommand.Execute(new object());
    }

    private readonly ICollectionView _demoItemsView;
    private DemoItem? _selectedItem;
    private int _selectedIndex;
    private string? _searchKeyword;
    private bool _controlsEnabled = true;

    public string? SearchKeyword
    {
        get => _searchKeyword;
        set
        {
            if (SetProperty(ref _searchKeyword, value))
            {
                _demoItemsView.Refresh();
            }
        }
    }

    public void NavigateTo(string name)
    {
        SearchKeyword = string.Empty;
        SelectedItem = DemoItems.First(page => page.Name == name);
        SelectedIndex = DemoItems.IndexOf(SelectedItem);
    }

    public ObservableCollection<DemoItem> DemoItems { get; }
    public ObservableCollection<DemoItem> MainDemoItems { get; }
    public ObservableCollection<DemoItem> RailDemoItems { get; }

    public DemoItem? SelectedItem
    {
        get => _selectedItem;
        set => SetProperty(ref _selectedItem, value);
    }

    public int SelectedIndex
    {
        get => _selectedIndex;
        set => SetProperty(ref _selectedIndex, value);
    }

    public bool ControlsEnabled
    {
        get => _controlsEnabled;
        set => SetProperty(ref _controlsEnabled, value);
    }

    public AnotherCommandImplementation HomeCommand { get; }
    public AnotherCommandImplementation MovePrevCommand { get; }
    public AnotherCommandImplementation MoveNextCommand { get; }
    public AnotherCommandImplementation DismissAllNotificationsCommand { get; }
    public AnotherCommandImplementation AddNewNotificationCommand { get; }

    private static IEnumerable<DemoItem> GenerateDemoItems(ISnackbarMessageQueue snackbarMessageQueue)
    {
        if (snackbarMessageQueue is null)
            throw new ArgumentNullException(nameof(snackbarMessageQueue));

        yield return new DemoItem(
            "Palette",
            typeof(PaletteSelector),
            [
                DocumentationLink.WikiLink("Brush-Names", "Brushes"),
                DocumentationLink.WikiLink("Custom-Palette-Hues", "Custom Palettes"),
                DocumentationLink.WikiLink("Swatches-and-Recommended-Colors", "Swatches"),
                DocumentationLink.DemoPageLink<PaletteSelector>("Demo View"),
                DocumentationLink.DemoPageLink<PaletteSelectorViewModel>("Demo View Model"),
                DocumentationLink.ApiLink<PaletteHelper>()
            ],
            selectedIcon: PackIconKind.Palette,
            unselectedIcon: PackIconKind.PaletteOutline);

        yield return new DemoItem(
            "Color Picker",
            typeof(ColorPickers),
            [
                DocumentationLink.DemoPageLink<ColorPickers>(),
                DocumentationLink.ApiLink<ColorPicker>()
            ],
            selectedIcon: PackIconKind.PaletteSwatch,
            unselectedIcon: PackIconKind.PaletteSwatchOutline);

        yield return new DemoItem(
            "Color Tool",
            typeof(ColorTool),
            [
                DocumentationLink.WikiLink("Brush-Names", "Brushes"),
                DocumentationLink.WikiLink("Custom-Palette-Hues", "Custom Palettes"),
                DocumentationLink.WikiLink("Swatches-and-Recommended-Colors", "Swatches"),
                DocumentationLink.DemoPageLink<ColorTool>("Demo View"),
                DocumentationLink.DemoPageLink<ColorToolViewModel>("Demo View Model"),
                DocumentationLink.ApiLink<PaletteHelper>()
            ],
            selectedIcon: PackIconKind.Eyedropper,
            unselectedIcon: PackIconKind.EyedropperVariant);

        yield return new DemoItem(
            "Dynamic Color Tool",
            typeof(DynamicColorTool),
            [
                DocumentationLink.DemoPageLink<DynamicColorTool>("Demo View"),
                DocumentationLink.DemoPageLink<DynamicColorToolViewModel>("Demo View Model", "Domain"),
                DocumentationLink.ApiLink<MaterialDynamicColors>()
            ],
            selectedIcon: PackIconKind.PaletteSwatch,
            unselectedIcon: PackIconKind.PaletteSwatchOutline);

        yield return new DemoItem(
            "Buttons",
            typeof(Buttons),
            [
                DocumentationLink.WikiLink("Button-Styles", "Buttons"),
                DocumentationLink.DemoPageLink<Buttons>("Demo View"),
                DocumentationLink.DemoPageLink<ButtonsViewModel>("Demo View Model"),
                DocumentationLink.StyleLink("Button"),
                DocumentationLink.StyleLink("PopupBox", true),
                DocumentationLink.ApiLink<PopupBox>()
            ],
            selectedIcon: PackIconKind.GestureTapHold,
            unselectedIcon: PackIconKind.GestureTapHold);

        yield return new DemoItem(
            "Toggles",
            typeof(Toggles),
            [
                DocumentationLink.DemoPageLink<Toggles>(),
                DocumentationLink.StyleLink("ToggleButton", true),
                DocumentationLink.StyleLink("CheckBox")
            ],
            selectedIcon: PackIconKind.ToggleSwitch,
            unselectedIcon: PackIconKind.ToggleSwitchOffOutline);

        yield return new DemoItem(
            "Desktop layout",
            typeof(DesktopLayout),
            [
                DocumentationLink.DemoPageLink<DesktopLayout>(),
                DocumentationLink.StyleLink("GridSplitter"),
                DocumentationLink.StyleLink("StatusBar"),
                DocumentationLink.StyleLink("Label"),
                DocumentationLink.StyleLink("Hyperlink")
            ],
            selectedIcon: PackIconKind.DockTop,
            unselectedIcon: PackIconKind.DockTop);

        yield return new DemoItem(
            "Rating Bar",
            typeof(RatingBar),
            [
                DocumentationLink.DemoPageLink<RatingBar>(),
                DocumentationLink.StyleLink("RatingBar"),
                DocumentationLink.ApiLink<RatingBar>()
            ],
            selectedIcon: PackIconKind.Star,
            unselectedIcon: PackIconKind.StarOutline);

        yield return new DemoItem(
            "Fields",
            typeof(Fields),
            [
                DocumentationLink.DemoPageLink<Fields>(),
                DocumentationLink.StyleLink("TextBox")
            ],
            selectedIcon: PackIconKind.Pencil,
            unselectedIcon: PackIconKind.PencilOutline);

        yield return new DemoItem(
            "Validation errors",
            typeof(ValidationErrors),
            [
                DocumentationLink.DemoPageLink<ValidationErrors>(),
                DocumentationLink.DemoPageLink<ValidationErrorsViewModel>("Demo View Model"),
                DocumentationLink.StyleLink("ValidationErrorTemplate")
            ],
            selectedIcon: PackIconKind.TextBoxCheck,
            unselectedIcon: PackIconKind.TextBoxCheckOutline);

        yield return new DemoItem(
            "Suggestions and scrolling",
            typeof(SuggestionsAndScrolling),
            [
                DocumentationLink.DemoPageLink<SuggestionsAndScrolling>(),
                DocumentationLink.ApiLink<AutoSuggestBox>()
            ],
            selectedIcon: PackIconKind.Magnify,
            unselectedIcon: PackIconKind.Magnify);

        yield return new DemoItem(
            "Fields line up",
            typeof(FieldsLineUp),
            [
                DocumentationLink.DemoPageLink<FieldsLineUp>()
            ],
            selectedIcon: PackIconKind.PencilBox,
            unselectedIcon: PackIconKind.PencilBoxOutline);

        yield return new DemoItem(
            "ComboBoxes",
            typeof(ComboBoxes),
            [
                DocumentationLink.DemoPageLink<ComboBoxes>(),
                DocumentationLink.StyleLink("ComboBox", true)
            ],
            selectedIcon: PackIconKind.CheckboxMarked,
            unselectedIcon: PackIconKind.CheckboxMarkedOutline);

        yield return new DemoItem(
            "Pickers",
            typeof(Pickers),
            [
                DocumentationLink.DemoPageLink<Pickers>(),
                DocumentationLink.StyleLink("Clock"),
                DocumentationLink.StyleLink("DatePicker"),
                DocumentationLink.ApiLink<TimePicker>()
            ],
            selectedIcon: PackIconKind.Clock,
            unselectedIcon: PackIconKind.ClockOutline);

        yield return new DemoItem(
            "Sliders",
            typeof(Sliders),
            [
                DocumentationLink.DemoPageLink<Sliders>(),
                DocumentationLink.StyleLink("Slider", true)
            ],
            selectedIcon: PackIconKind.TuneVariant,
            unselectedIcon: PackIconKind.TuneVariant);

        yield return new DemoItem(
            "Chips",
            typeof(Chips),
            [
                DocumentationLink.DemoPageLink<Chips>(),
                DocumentationLink.StyleLink("Chip"),
                DocumentationLink.ApiLink<Chip>()
            ],
            selectedIcon: PackIconKind.None,
            unselectedIcon: PackIconKind.None);

        yield return new DemoItem(
            "Tabs",
            typeof(Tabs),
            [
                DocumentationLink.DemoPageLink<Tabs>(),
                DocumentationLink.StyleLink("TabControl", true)
            ],
            selectedIcon: PackIconKind.Tab,
            unselectedIcon: PackIconKind.TabUnselected);

        yield return new DemoItem(
            "Accessibility",
            typeof(AccessibilityChecks),
            [DocumentationLink.DemoPageLink<AccessibilityChecks>()],
            selectedIcon: PackIconKind.Keyboard,
            unselectedIcon: PackIconKind.KeyboardOutline);

        yield return new DemoItem(
            "Design tokens",
            typeof(DesignTokens),
            [DocumentationLink.DemoPageLink<DesignTokens>()],
            selectedIcon: PackIconKind.FormatListBulleted,
            unselectedIcon: PackIconKind.FormatListBulleted);

        yield return new DemoItem(
            "Typography",
            typeof(Typography),
            [
                DocumentationLink.DemoPageLink<Typography>(),
                DocumentationLink.StyleLink("TextBlock", true)
            ],
            selectedIcon: PackIconKind.FormatSize,
            unselectedIcon: PackIconKind.FormatTitle)
        {
            HorizontalScrollBarVisibilityRequirement = ScrollBarVisibility.Auto
        };

        yield return new DemoItem(
            "Cards",
            typeof(Cards),
            [
                DocumentationLink.DemoPageLink<Cards>(),
                DocumentationLink.StyleLink("Card", true),
                DocumentationLink.ApiLink<Card>()
            ],
            selectedIcon: PackIconKind.Card,
            unselectedIcon: PackIconKind.CardOutline);

        yield return new DemoItem(
            "Alert",
            typeof(Alerts),
            [
                DocumentationLink.DemoPageLink<Alerts>(),
                DocumentationLink.StyleLink("Alert"),
                DocumentationLink.ApiLink<Alert>()
            ],
            selectedIcon: PackIconKind.AlertCircle,
            unselectedIcon: PackIconKind.AlertCircleOutline);

        yield return new DemoItem(
            "Icon Pack",
            typeof(IconPack),
            [
                DocumentationLink.DemoPageLink<IconPack>("Demo View"),
                DocumentationLink.DemoPageLink<IconPackViewModel>("Demo View Model"),
                DocumentationLink.ApiLink<PackIcon>()
            ],
            selectedIcon: PackIconKind.Robot,
            unselectedIcon: PackIconKind.RobotOutline,
            new IconPackViewModel(snackbarMessageQueue))
        {
            VerticalScrollBarVisibilityRequirement = ScrollBarVisibility.Disabled
        };

        yield return new DemoItem(
            "Colour Zones",
            typeof(ColorZones),
            [
                DocumentationLink.DemoPageLink<ColorZones>(),
                DocumentationLink.ApiLink<ColorZone>()
            ],
            selectedIcon: PackIconKind.Subtitles,
            unselectedIcon: PackIconKind.SubtitlesOutline);

        yield return new DemoItem(
            "Lists",
            typeof(Lists),
            [
                DocumentationLink.DemoPageLink<Lists>("Demo View"),
                DocumentationLink.DemoPageLink<ListsAndGridsViewModel>("Demo View Model", "Domain"),
                DocumentationLink.StyleLink("ListBox", true),
                DocumentationLink.StyleLink("Badged", true),
                DocumentationLink.StyleLink("Separator", true)
            ],
            selectedIcon: PackIconKind.FormatListBulletedSquare,
            unselectedIcon: PackIconKind.FormatListCheckbox);

        yield return new DemoItem(
            "Trees",
            typeof(Trees),
            [
                DocumentationLink.DemoPageLink<Trees>("Demo View"),
                DocumentationLink.DemoPageLink<TreesViewModel>("Demo View Model"),
                DocumentationLink.StyleLink("TreeView")
            ],
            selectedIcon: PackIconKind.FileTree,
            unselectedIcon: PackIconKind.FileTreeOutline);

        yield return new DemoItem(
            "Data Grids",
            typeof(DataGrids),
            [
                DocumentationLink.DemoPageLink<DataGrids>("Demo View"),
                DocumentationLink.DemoPageLink<ListsAndGridsViewModel>("Demo View Model", "Domain"),
                DocumentationLink.StyleLink("DataGrid")
            ],
            selectedIcon: PackIconKind.ViewGrid,
            unselectedIcon: PackIconKind.ViewGridOutline);

        yield return new DemoItem(
            "Expander",
            typeof(Expander),
            [
                DocumentationLink.DemoPageLink<Expander>(),
                DocumentationLink.StyleLink("Expander")
            ],
            selectedIcon: PackIconKind.UnfoldMoreHorizontal,
            unselectedIcon: PackIconKind.UnfoldMoreHorizontal);

        yield return new DemoItem(
            "Group Boxes",
            typeof(GroupBoxes),
            [
                DocumentationLink.DemoPageLink<GroupBoxes>(),
                DocumentationLink.StyleLink("GroupBox")
            ],
            selectedIcon: PackIconKind.TextBoxMultiple,
            unselectedIcon: PackIconKind.TextBoxMultipleOutline);

        yield return new DemoItem(
            "Menus & Tool Bars",
            typeof(MenusAndToolBars),
            [
                DocumentationLink.DemoPageLink<MenusAndToolBars>(),
                DocumentationLink.StyleLink("Menu", true),
                DocumentationLink.StyleLink("ToolBar")
            ],
            selectedIcon: PackIconKind.DotsHorizontalCircle,
            unselectedIcon: PackIconKind.DotsHorizontalCircleOutline);

        yield return new DemoItem(
            "Progress Indicators",
            typeof(Progress),
            [
                DocumentationLink.DemoPageLink<Progress>(),
                DocumentationLink.StyleLink("ProgressBar", true)
            ],
            selectedIcon: PackIconKind.ProgressClock,
            unselectedIcon: PackIconKind.ProgressClock);

        yield return new DemoItem(
            "Top App Bars",
            typeof(TopAppBars),
            [
                DocumentationLink.DemoPageLink<TopAppBars>(),
                DocumentationLink.StyleLink("TopAppBar", true),
                DocumentationLink.ApiLink<TopAppBar>()
            ],
            selectedIcon: PackIconKind.DockTop,
            unselectedIcon: PackIconKind.DockTop);

        yield return new DemoItem(
            "Navigation Rail",
            typeof(NavigationRail),
            [
                DocumentationLink.DemoPageLink<NavigationRail>(),
                DocumentationLink.StyleLink("NavigationRail", true),
            ],
            selectedIcon: PackIconKind.NavigationVariant,
            unselectedIcon: PackIconKind.NavigationVariantOutline);

        yield return new DemoItem(
            "Navigation Bar",
            typeof(NavigationBar),
            [
                DocumentationLink.DemoPageLink<NavigationBar>(),
                DocumentationLink.StyleLink("NavigationBar", true),
            ],
            selectedIcon: PackIconKind.NavigationVariant,
            unselectedIcon: PackIconKind.NavigationVariantOutline);

        yield return new DemoItem(
            "Dialogs",
            typeof(Dialogs),
            [
                DocumentationLink.WikiLink("Dialogs", "Dialogs"),
                DocumentationLink.DemoPageLink<Dialogs>("Demo View"),
                DocumentationLink.DemoPageLink<DialogsViewModel>("Demo View Model", "Domain"),
                DocumentationLink.ApiLink<DialogHost>()
            ],
            selectedIcon: PackIconKind.CommentAlert,
            unselectedIcon: PackIconKind.CommentAlertOutline)
        {
            HorizontalScrollBarVisibilityRequirement = ScrollBarVisibility.Auto
        };

        yield return new DemoItem(
            "Drawer",
            typeof(Drawers),
            [
                DocumentationLink.DemoPageLink<Drawers>("Demo View"),
                DocumentationLink.StyleLink("NavigationDrawer", true),
                DocumentationLink.ApiLink<DrawerHost>()
            ],
            selectedIcon: PackIconKind.ExpandAll,
            unselectedIcon: PackIconKind.ExpandAll);

        yield return new DemoItem(
            "Snackbar",
            typeof(Snackbars),
            [
                DocumentationLink.WikiLink("Snackbar", "Snackbar"),
                DocumentationLink.DemoPageLink<Snackbars>(),
                DocumentationLink.StyleLink("Snackbar", true),
                DocumentationLink.ApiLink<Snackbar>(),
                DocumentationLink.ApiLink<ISnackbarMessageQueue>()
            ],
            selectedIcon: PackIconKind.InformationCircle,
            unselectedIcon: PackIconKind.InformationCircleOutline);

        yield return new DemoItem(
            "Transitions",
            typeof(Transitions),
            [
                DocumentationLink.WikiLink("Transitions", "Transitions"),
                DocumentationLink.DemoPageLink<Transitions>(),
                DocumentationLink.ApiLink<Transitioner>("Transitions"),
                DocumentationLink.ApiLink<TransitionerSlide>("Transitions"),
                DocumentationLink.ApiLink<TransitioningContent>("Transitions"),
            ],
            selectedIcon: PackIconKind.TransitionMasked,
            unselectedIcon: PackIconKind.Transition);

        yield return new DemoItem(
            "Elevation",
            typeof(Elevation),
            [
                DocumentationLink.DemoPageLink<Elevation>(),
                DocumentationLink.StyleLink("Shadows"),
                DocumentationLink.SpecsLink("https://m3.material.io/styles/elevation/overview", "Elevation")
            ],
            selectedIcon: PackIconKind.BoxShadow,
            unselectedIcon: PackIconKind.BoxShadow);

        yield return new DemoItem(
            "ToolTips",
            typeof(ToolTips),
            [
                DocumentationLink.DemoPageLink<ToolTips>(),
                DocumentationLink.StyleLink("ToolTip", true),
                DocumentationLink.DemoPageLink<ToolTipsViewModel>("Demo View Model", "Domain"),
            ],
            selectedIcon: PackIconKind.Tooltip,
            unselectedIcon: PackIconKind.Tooltip);

        yield return new DemoItem(
            nameof(NumericUpDown),
            typeof(NumericUpDown),
            [
                DocumentationLink.DemoPageLink<NumericUpDown>(),
                DocumentationLink.StyleLink(nameof(NumericUpDown)),
                DocumentationLink.ApiLink<NumericUpDown>(),
                DocumentationLink.ApiLink<DecimalUpDown>(),
                DocumentationLink.ApiLink<UpDownBase>()
            ],
            selectedIcon: PackIconKind.Counter,
            unselectedIcon: PackIconKind.Counter);
    }

    private bool DemoItemsFilter(object obj)
    {
        if (string.IsNullOrWhiteSpace(_searchKeyword))
        {
            return true;
        }

        return obj is DemoItem item
               && item.Name.ToLower().Contains(_searchKeyword!.ToLower());
    }

    [RelayCommand]
    private async Task OpenQuickSearchAsync()
    {
        var quickSearchDialog = new QuickSearchDialog
        {
            DataContext = new QuickSearchDialogViewModel(DemoItems)
        };
        var result = await DialogHost.Show(quickSearchDialog, "RootDialog");
        if (result is DemoItem selectedItem)
        {
            SelectedItem = selectedItem;
            SelectedIndex = DemoItems.IndexOf(selectedItem);
        }
    }
}
