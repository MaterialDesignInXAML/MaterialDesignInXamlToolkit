using System.ComponentModel;
using System.Threading;
using System.Windows.Media;
using System.Windows.Threading;
using MaterialDesignThemes.UITests.Samples.DialogHost;

using static MaterialDesignThemes.UITests.MaterialDesignSpec;

namespace MaterialDesignThemes.UITests.WPF.DialogHosts;

public class DialogHostTests : TestBase
{
    public static IEnumerable<string?> DialogHostStyles()
    {
        yield return null; // this acts like the default style
        yield return "MaterialDesignEmbeddedDialogHost";
    }

    public DialogHostTests()
    {
        AttachedDebuggerToRemoteProcess = false;
    }

    [Test]
    [DoesNotRequireInteraction]
    [MethodDataSource(nameof(DialogHostStyles))]
    public async Task WaitForOpenAndClosed_CompletesAfterDialogAnimates(string? dialogHostStyle)
    {
        var dialogHost = await LoadXaml<DialogHost>("<materialDesign:DialogHost />");
        if (dialogHostStyle is not null)
        {
            await dialogHost.RemoteExecute(SetDialogHostStyle, dialogHostStyle);
        }

        await dialogHost.RemoteExecute(OpenAndWaitForCompletion);
        await Assert.That(dialogHost.GetIsOpen()).IsTrue();

        await dialogHost.RemoteExecute(CloseAndWaitForCompletion);
        await Assert.That(dialogHost.GetIsOpen()).IsFalse();

        static async Task OpenAndWaitForCompletion(DialogHost dialogHost)
        {
            CancellationTokenSource cts = new(TimeSpan.FromSeconds(30));
            Task wait = dialogHost.WaitForOpened(cts.Token);
            dialogHost.IsOpen = true;
            await wait;
        }

        static async Task CloseAndWaitForCompletion(DialogHost dialogHost)
        {
            CancellationTokenSource cts = new(TimeSpan.FromSeconds(30));
            Task wait = dialogHost.WaitForClosed(cts.Token);
            dialogHost.IsOpen = false;
            await wait;
        }
    }

    [Test]
    [DoesNotRequireInteraction]
    public async Task WaitAlreadyReachedState_CompletesImmediately()
    {
        var dialogHost = await LoadXaml<DialogHost>("<materialDesign:DialogHost />");

        await dialogHost.RemoteExecute(OpenAndWaitForCompletionTwice);
        await Assert.That(dialogHost.GetIsOpen()).IsTrue();

        await dialogHost.RemoteExecute(CloseAndWaitForCompletionTwice);
        await Assert.That(dialogHost.GetIsOpen()).IsFalse();

        static async Task OpenAndWaitForCompletionTwice(DialogHost dialogHost)
        {
            CancellationTokenSource cts = new(TimeSpan.FromSeconds(30));
            Task wait = dialogHost.WaitForOpened(cts.Token);
            dialogHost.IsOpen = true;
            await wait;
            await dialogHost.WaitForOpened(cts.Token);
        }

        static async Task CloseAndWaitForCompletionTwice(DialogHost dialogHost)
        {
            CancellationTokenSource cts = new(TimeSpan.FromSeconds(30));
            Task wait = dialogHost.WaitForClosed(cts.Token);
            dialogHost.IsOpen = false;
            await wait;
            await dialogHost.WaitForClosed(cts.Token);
        }
    }

    [Test]
    public async Task OnOpenDialog_OverlayCoversContent()
    {
        IVisualElement<DialogHost> dialogHost = (await LoadUserControl<WithCounter>()).As<DialogHost>();
        var overlay = await dialogHost.GetElement<Grid>("PART_ContentCoverGrid");

        var resultTextBlock = await dialogHost.GetElement<TextBlock>("ResultTextBlock");
        await Wait.For(async () => await resultTextBlock.GetText() == "Clicks: 0");

        var testOverlayButton = await dialogHost.GetElement<Button>("TestOverlayButton");
        await testOverlayButton.LeftClick();
        await Wait.For(async () => await resultTextBlock.GetText() == "Clicks: 1");

        var showDialogButton = await dialogHost.GetElement<Button>("ShowDialogButton");
        await showDialogButton.LeftClick();
        await dialogHost.WaitForOpened();

        var closeDialogButton = await dialogHost.GetElement<Button>("CloseDialogButton");

        await testOverlayButton.LeftClick();
        await Wait.For(async () => await resultTextBlock.GetText() == "Clicks: 1");
        await closeDialogButton.LeftClick();
        await dialogHost.WaitForClosed();
        await Assert.That(await overlay.GetVisibility()).IsNotEqualTo(Visibility.Visible);

        await testOverlayButton.LeftClick();
        await Wait.For(async () =>
        {
            await Assert.That((await resultTextBlock.GetText())!).IsEqualTo("Clicks: 2");
        });
    }

    [Test]
    [Description("Issue 2282")]
    public async Task ClosingDialogWithIsOpenProperty_ShouldRaiseDialogClosingEvent()
    {
        IVisualElement<DialogHost> dialogHost = (await LoadUserControl<ClosingEventCounter>()).As<DialogHost>();
        var showButton = await dialogHost.GetElement<Button>("ShowDialogButton");
        var closeButton = await dialogHost.GetElement<Button>("CloseButton");
        var resultTextBlock = await dialogHost.GetElement<TextBlock>("ResultTextBlock");

        await showButton.LeftClick();
        await dialogHost.WaitForOpened();
        await closeButton.LeftClick();

        await Wait.For(async () =>
        {
            await Assert.That(await resultTextBlock.GetText()).IsEqualTo("1");
        });
    }

    [Test]
    [Description("Issue 2398")]
    public async Task FontSettingsShouldInheritIntoDialog()
    {
        IVisualElement grid = await LoadXaml<Grid>(@"
<Grid TextElement.FontSize=""42""
      TextElement.FontFamily=""Times New Roman""
      TextElement.FontWeight=""ExtraBold"">
  <Grid.ColumnDefinitions>
    <ColumnDefinition />
    <ColumnDefinition />
  </Grid.ColumnDefinitions>
  <materialDesign:DialogHost x:Name=""DialogHost1"">
    <materialDesign:DialogHost.DialogContent>
      <TextBlock Text=""Some Text"" x:Name=""TextBlock1"" />
    </materialDesign:DialogHost.DialogContent>
    <Button Content=""Show Dialog"" x:Name=""ShowButton1"" Command=""{x:Static materialDesign:DialogHost.OpenDialogCommand}"" />
  </materialDesign:DialogHost>
  <materialDesign:DialogHost Style=""{StaticResource MaterialDesignEmbeddedDialogHost}"" x:Name=""DialogHost2"" Grid.Column=""1"">
    <materialDesign:DialogHost.DialogContent>
      <TextBlock Text=""Some Text"" x:Name=""TextBlock2"" />
    </materialDesign:DialogHost.DialogContent>
    <Button Content=""Show Dialog"" x:Name=""ShowButton2"" Command=""{x:Static materialDesign:DialogHost.OpenDialogCommand}"" />
  </materialDesign:DialogHost>
</Grid>");
        var showButton1 = await grid.GetElement<Button>("ShowButton1");
        var showButton2 = await grid.GetElement<Button>("ShowButton2");

        await showButton1.LeftClick();
        await showButton2.LeftClick();

        var dialogHost1 = await grid.GetElement<DialogHost>("DialogHost1");
        var dialogHost2 = await grid.GetElement<DialogHost>("DialogHost2");
        await dialogHost1.WaitForOpened();
        await dialogHost2.WaitForOpened();

        var text1 = await grid.GetElement<TextBlock>("TextBlock1");
        var text2 = await grid.GetElement<TextBlock>("TextBlock2");

        await Assert.That(await text1.GetFontSize()).IsEqualTo(42);
        await Assert.That((await text1.GetFontFamily())?.FamilyNames.Values.Contains("Times New Roman")).IsTrue();
        await Assert.That(await text1.GetFontWeight()).IsEqualTo(FontWeights.ExtraBold);

        await Assert.That(await text2.GetFontSize()).IsEqualTo(42);
        await Assert.That((await text2.GetFontFamily())?.FamilyNames.Values.Contains("Times New Roman")).IsTrue();
        await Assert.That(await text2.GetFontWeight()).IsEqualTo(FontWeights.ExtraBold);
    }

    [Test]
    [Description("PR 2236")]
    public async Task ContentBackground_SetsDialogBackground()
    {
        IVisualElement grid = await LoadXaml<Grid>(@"
<Grid>
  <Grid.ColumnDefinitions>
    <ColumnDefinition />
    <ColumnDefinition />
  </Grid.ColumnDefinitions>
  <materialDesign:DialogHost DialogBackground=""Red"" x:Name=""DialogHost1"">
    <materialDesign:DialogHost.DialogContent>
      <TextBlock Text=""Some Text"" x:Name=""TextBlock1"" />
    </materialDesign:DialogHost.DialogContent>
    <Button Content=""Show Dialog"" x:Name=""ShowButton1"" Command=""{x:Static materialDesign:DialogHost.OpenDialogCommand}"" />
  </materialDesign:DialogHost>
  <materialDesign:DialogHost Style=""{StaticResource MaterialDesignEmbeddedDialogHost}"" DialogBackground=""Red"" x:Name=""DialogHost2"" Grid.Column=""1"">
    <materialDesign:DialogHost.DialogContent>
      <TextBlock Text=""Some Text"" x:Name=""TextBlock2"" />
    </materialDesign:DialogHost.DialogContent>
    <Button Content=""Show Dialog"" x:Name=""ShowButton2"" Command=""{x:Static materialDesign:DialogHost.OpenDialogCommand}"" />
  </materialDesign:DialogHost>
</Grid>");
        var showButton1 = await grid.GetElement<Button>("ShowButton1");
        var showButton2 = await grid.GetElement<Button>("ShowButton2");

        await showButton1.LeftClick();
        await showButton2.LeftClick();

        var dialogHost1 = await grid.GetElement<DialogHost>("DialogHost1");
        var dialogHost2 = await grid.GetElement<DialogHost>("DialogHost2");
        await dialogHost1.WaitForOpened();
        await dialogHost2.WaitForOpened();

        var card1 = await dialogHost1.GetElement<Card>("PART_PopupContentElement");
        var card2 = await dialogHost2.GetElement<Card>("PART_PopupContentElement");

        await Assert.That(await card1.GetBackgroundColor()).IsEqualTo(Colors.Red);
        await Assert.That(await card2.GetBackgroundColor()).IsEqualTo(Colors.Red);
    }

    [Test]
    [Arguments(BaseTheme.Inherit)]
    [Arguments(BaseTheme.Dark)]
    [Arguments(BaseTheme.Light)]
    public async Task DialogBackgroundShouldInheritThemeBackground(BaseTheme dialogTheme)
    {
        IVisualElement grid = await LoadXaml<Grid>($@"
<Grid>
  <Grid.ColumnDefinitions>
    <ColumnDefinition />
    <ColumnDefinition />
  </Grid.ColumnDefinitions>

  <materialDesign:DialogHost DialogTheme=""{dialogTheme}"" x:Name=""DialogHost1"">
    <materialDesign:DialogHost.DialogContent>
      <TextBlock Text=""Some Text"" x:Name=""TextBlock1"" Margin=""50"" />
    </materialDesign:DialogHost.DialogContent>
    <Button Content=""Show Dialog"" x:Name=""ShowButton1"" Command=""{{x:Static materialDesign:DialogHost.OpenDialogCommand}}"" />
  </materialDesign:DialogHost>

  <materialDesign:DialogHost Style=""{{StaticResource MaterialDesignEmbeddedDialogHost}}"" DialogTheme=""{dialogTheme}"" x:Name=""DialogHost2"" Grid.Column=""1"">
    <materialDesign:DialogHost.DialogContent>
      <TextBlock Text=""Some Text"" x:Name=""TextBlock2"" Margin=""50"" />
    </materialDesign:DialogHost.DialogContent>
    <Button Content=""Show Dialog"" x:Name=""ShowButton2"" Command=""{{x:Static materialDesign:DialogHost.OpenDialogCommand}}"" />
  </materialDesign:DialogHost>

</Grid>");
        var showButton1 = await grid.GetElement<Button>("ShowButton1");
        var showButton2 = await grid.GetElement<Button>("ShowButton2");

        await showButton1.LeftClick();
        await showButton2.LeftClick();

        var dialogHost1 = await grid.GetElement<DialogHost>("DialogHost1");
        var dialogHost2 = await grid.GetElement<DialogHost>("DialogHost2");
        await dialogHost1.WaitForOpened();
        await dialogHost2.WaitForOpened();

        var card1 = await dialogHost1.GetElement<Card>("PART_PopupContentElement");
        var card2 = await dialogHost2.GetElement<Card>("PART_PopupContentElement");

        IResource paperResource1 = await card1.GetResource("MaterialDesign.Brush.Background");
        var paperBrush1 = paperResource1.GetAs<SolidColorBrush>();
        await Assert.That(paperBrush1).IsNotNull();
        paperBrush1!.Freeze();
        IResource paperResource2 = await card1.GetResource("MaterialDesign.Brush.Background");
        var paperBrush2 = paperResource2.GetAs<SolidColorBrush>();
        await Assert.That(paperBrush2).IsNotNull();
        paperBrush2!.Freeze();

        await Assert.That(await card1.GetBackgroundColor()).IsEqualTo(paperBrush1.Color);
        await Assert.That(await card2.GetBackgroundColor()).IsEqualTo(paperBrush2.Color);

        var textBlock1 = await dialogHost1.GetElement<TextBlock>("TextBlock1");
        var textBlock2 = await dialogHost2.GetElement<TextBlock>("TextBlock2");

        Color? foreground1 = await textBlock1.GetForegroundColor();
        Color foreground1Value = await Assert.That(foreground1).IsNotNull();
        await AssertContrastRatio(
            foreground1Value,
            await textBlock1.GetEffectiveBackground(),
            MinimumContrastSmallText);

        Color? foreground2 = await textBlock2.GetForegroundColor();
        Color foreground2Value = await Assert.That(foreground2).IsNotNull();
        await AssertContrastRatio(
            foreground2Value,
            await textBlock2.GetEffectiveBackground(),
            MinimumContrastSmallText);
    }

    [Test]
    [Description("Issue 2772")]
    public async Task CornerRadius_AppliedToContentCoverBorder_WhenSetOnDialogHost()
    {
        IVisualElement grid = await LoadXaml<Grid>(@"
<Grid>
  <materialDesign:DialogHost x:Name=""DialogHost"" CornerRadius=""1,2,3,4"">
    <materialDesign:DialogHost.DialogContent>
      <TextBlock Text=""Some Text"" />
    </materialDesign:DialogHost.DialogContent>
    <Button Content=""Show Dialog"" x:Name=""ShowButton"" Command=""{x:Static materialDesign:DialogHost.OpenDialogCommand}"" />
  </materialDesign:DialogHost>
</Grid>");

        var showButton = await grid.GetElement<Button>("ShowButton");
        var dialogHost = await grid.GetElement<DialogHost>("DialogHost");

        await showButton.LeftClick();
        await dialogHost.WaitForOpened();

        var contentCoverBorder = await dialogHost.GetElement<Border>("ContentCoverBorder");

        await Assert.That((await contentCoverBorder.GetCornerRadius()).TopLeft).IsEqualTo(1);
        await Assert.That((await contentCoverBorder.GetCornerRadius()).TopRight).IsEqualTo(2);
        await Assert.That((await contentCoverBorder.GetCornerRadius()).BottomRight).IsEqualTo(3);
        await Assert.That((await contentCoverBorder.GetCornerRadius()).BottomLeft).IsEqualTo(4);
    }

    [Test]
    [Description("Issue 2772")]
    public async Task CornerRadius_AppliedToContentCoverBorder_WhenSetOnEmbeddedDialogHost()
    {
        IVisualElement grid = await LoadXaml<Grid>(@"
<Grid>
  <materialDesign:DialogHost x:Name=""DialogHost"" Style=""{StaticResource MaterialDesignEmbeddedDialogHost}"" CornerRadius=""1,2,3,4"">
    <materialDesign:DialogHost.DialogContent>
      <TextBlock Text=""Some Text"" />
    </materialDesign:DialogHost.DialogContent>
    <Button Content=""Show Dialog"" x:Name=""ShowButton"" Command=""{x:Static materialDesign:DialogHost.OpenDialogCommand}"" />
  </materialDesign:DialogHost>
</Grid>");

        var showButton = await grid.GetElement<Button>("ShowButton");
        var dialogHost = await grid.GetElement<DialogHost>("DialogHost");

        await showButton.LeftClick();
        await dialogHost.WaitForOpened();

        var contentCoverBorder = await dialogHost.GetElement<Border>("ContentCoverBorder");

        await Assert.That((await contentCoverBorder.GetCornerRadius()).TopLeft).IsEqualTo(1);
        await Assert.That((await contentCoverBorder.GetCornerRadius()).TopRight).IsEqualTo(2);
        await Assert.That((await contentCoverBorder.GetCornerRadius()).BottomRight).IsEqualTo(3);
        await Assert.That((await contentCoverBorder.GetCornerRadius()).BottomLeft).IsEqualTo(4);
    }

    [Test]
    [Description("Issue 3069")]
    public async Task DialogHost_WithOpenDialog_ShowsPopupWhenLoaded()
    {
        IVisualElement<Grid> rootGrid = (await LoadUserControl<LoadAndUnloadControl>()).As<Grid>();

        IVisualElement<Button> loadButton = await rootGrid.GetElement<Button>("LoadDialogHost");
        IVisualElement<Button> unloadButton = await rootGrid.GetElement<Button>("UnloadDialogHost");
        IVisualElement<Button> toggleButton = await rootGrid.GetElement<Button>("ToggleIsOpen");

        IVisualElement<DialogHost> dialogHost = await rootGrid.GetElement<DialogHost>("DialogHost");
        IVisualElement<Button> closeButton = await dialogHost.GetElement<Button>("CloseButton");

        await toggleButton.LeftClick();
        await dialogHost.WaitForOpened();

        await Assert.That(await dialogHost.GetIsOpen()).IsTrue();
        await Assert.That(await closeButton.GetIsVisible()).IsTrue();

        await unloadButton.LeftClick();

        await Wait.For(async () => await Assert.That(await closeButton.GetIsVisible()).IsFalse() == false);

        await loadButton.LeftClick();

        await Wait.For(async () => await Assert.That(await closeButton.GetIsVisible()).IsTrue());

        await closeButton.LeftClick();
        await dialogHost.WaitForClosed();

        await Assert.That(await dialogHost.GetIsOpen()).IsFalse();
    }

    [Test]
    [Description("Issue 3735")]
    [Arguments(false)]
    [Arguments(true)]
    public async Task ReopeningParentDialog_RestoresOpenNestedDialog(bool disableTransitions)
    {
        var parent = await LoadXaml<DialogHost>("<materialDesign:DialogHost Identifier=\"Parent\" />");
        string? failure = await parent.RemoteExecute(ReopenParent, disableTransitions);
        await Assert.That(failure).IsNull();

        var nested = await parent.GetElement<DialogHost>("NestedDialog");
        var closeButton = await nested.GetElement<Button>("CloseNestedDialog");
        await closeButton.LeftClick();
        await nested.WaitForClosed();
        await Assert.That(await nested.GetIsOpen()).IsFalse();
        await Wait.For(async () => await closeButton.RemoteExecute(IsDisconnected));

        var background = await nested.GetElement<Button>("ParentContent");
        await background.LeftClick();
        await Wait.For(async () => await background.GetContent() is "Clicked");

        static bool IsDisconnected(Button button) => PresentationSource.FromVisual(button) is null;

        static async Task<string?> ReopenParent(DialogHost parent, bool disableTransitions)
        {
            using CancellationTokenSource timeout = new(TimeSpan.FromSeconds(15));
            CancellationToken token = timeout.Token;
            var background = new Button { Name = "ParentContent", Content = "Parent content" };
            background.Click += (_, _) => background.Content = "Clicked";
            var closeButton = new Button { Name = "CloseNestedDialog", Content = "Close nested dialog" };
            var nested = new DialogHost
            {
                Name = "NestedDialog",
                Width = 300,
                Height = 200,
                Content = background,
                DialogContent = closeButton
            };
            closeButton.Command = DialogHost.CloseDialogCommand;
            closeButton.CommandTarget = nested;
            TransitionAssist.SetDisableTransitions(parent, disableTransitions);
            TransitionAssist.SetDisableTransitions(nested, disableTransitions);

            Task<object?> parentDialog = DialogHost.Show(nested, "Parent");
            await parent.WaitForOpened(token);
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
            nested.IsOpen = true;
            DialogSession nestedSession = nested.CurrentSession!;
            await nested.WaitForOpened(token);
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);

            var popupContent = (FrameworkElement)nested.Template.FindName(DialogHost.PopupContentPartName, nested);
            var cover = (Grid)nested.Template.FindName(DialogHost.ContentCoverGridName, nested);
            var backgroundPoint = new Point(nested.ActualWidth / 2, nested.ActualHeight / 2);

            for (int cycle = 0; cycle <= 2; cycle++)
            {
                if (!nested.IsOpen || !ReferenceEquals(nested.CurrentSession, nestedSession) ||
                    !closeButton.IsVisible || !closeButton.IsHitTestVisible || popupContent.Opacity != 1 ||
                    PresentationSource.FromVisual(closeButton) is null ||
                    !cover.IsVisible || !ReferenceEquals(nested.InputHitTest(backgroundPoint), cover))
                {
                    return $"Cycle {cycle}: IsOpen={nested.IsOpen}, same session={ReferenceEquals(nested.CurrentSession, nestedSession)}, " +
                        $"dialog visible={closeButton.IsVisible}, dialog hit-testable={closeButton.IsHitTestVisible}, " +
                        $"opacity={popupContent.Opacity}, has presentation source={PresentationSource.FromVisual(closeButton) is not null}, " +
                        $"cover visible={cover.IsVisible}, background hit target={nested.InputHitTest(backgroundPoint)}";
                }

                if (cycle == 2)
                    break;

                Task closed = parent.WaitForClosed(token);
                parent.CurrentSession!.Close();
                await parentDialog.WaitAsync(token);
                await closed;
                await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                if (closeButton.IsVisible || !nested.IsOpen || !ReferenceEquals(nested.CurrentSession, nestedSession))
                    return $"Cycle {cycle}: closing the parent did not hide the nested dialog and preserve its session";

                parentDialog = DialogHost.Show(nested, "Parent");
                await parent.WaitForOpened(token);
                await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
            }

            return null;
        }
    }

    [Test]
    [DoesNotRequireInteraction]
    public async Task ReopeningParentDialog_WithoutStateMonitorNotifications_RestoresNestedDialog()
    {
        var parent = await LoadXaml<DialogHost>("<materialDesign:DialogHost Identifier=\"Parent\" />");
        await Assert.That(await parent.RemoteExecute(Reopens)).IsTrue();

        static async Task<bool> Reopens(DialogHost parent)
        {
            using CancellationTokenSource timeout = new(TimeSpan.FromSeconds(15));
            CancellationToken token = timeout.Token;
            var button = new Button { Content = "Nested dialog" };
            var nested = new DialogHost { Width = 300, Height = 200, DialogContent = button };

            Task<object?> parentDialog = DialogHost.Show(nested, "Parent");
            await parent.WaitForOpened(token);
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
            nested.IsOpen = true;
            DialogSession? session = nested.CurrentSession;
            await nested.WaitForOpened(token);

            Task closed = parent.WaitForClosed(token);
            parent.CurrentSession!.Close();
            await parentDialog.WaitAsync(token);
            await closed;
            await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);

            var root = (FrameworkElement)parent.Template.FindName(DialogHost.RootContentPartName, parent);
            var states = VisualStateManager.GetVisualStateGroups(root).OfType<VisualStateGroup>()
                .Single(group => group.Name == DialogHost.VisualStateGroupName);
            // Keep the WPF transition but omit the toolkit notification, as a custom template can.
            MaterialDesignThemes.Wpf.Internal.VisualStateMonitor.SetMonitor(root, null);

            TaskCompletionSource opened = new(TaskCreationOptions.RunContinuationsAsynchronously);
            states.CurrentStateChanged += OnStateChanged;
            try
            {
                _ = DialogHost.Show(nested, "Parent");
                await opened.Task.WaitAsync(token);
                await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                return nested.IsOpen && ReferenceEquals(nested.CurrentSession, session) &&
                    button.IsVisible && PresentationSource.FromVisual(button) is not null;
            }
            finally
            {
                states.CurrentStateChanged -= OnStateChanged;
            }

            void OnStateChanged(object? sender, VisualStateChangedEventArgs args)
            {
                if (args.NewState.Name == DialogHost.OpenStateName)
                    opened.TrySetResult();
            }
        }
    }

    [Test]
    [Description("Issue 3094")]
    public async Task DialogHost_ChangesSelectedTabItem_DoesNotPerformTabChangeWhenRestoringFocus()
    {
        IVisualElement<Grid> rootGrid = (await LoadUserControl<RestoreFocus>()).As<Grid>();
        IVisualElement<DialogHost> dialogHost = await rootGrid.GetElement<DialogHost>("DialogHost");
        IVisualElement<TabItem> tabItem1 = await rootGrid.GetElement<TabItem>("TabItem1");
        IVisualElement<TabItem> tabItem2 = await rootGrid.GetElement<TabItem>("TabItem2");
        IVisualElement<Button> navigateHomeButton = await rootGrid.GetElement<Button>("NavigateHomeButton");

        // Select TabItem2
        await tabItem2.LeftClick();

        // Open menu
        IVisualElement<MenuItem> menuItem1 = await rootGrid.GetElement<MenuItem>("MenuItem1");
        await menuItem1.LeftClick();
        await Task.Delay(1000, TestContext.Current!.Execution.CancellationToken); // Wait for menu to open
        IVisualElement<MenuItem> menuItem2 = await rootGrid.GetElement<MenuItem>("MenuItem2");
        await menuItem2.LeftClick();
        await dialogHost.WaitForOpened();

        // Click navigate button
        await navigateHomeButton.LeftClick();
        await dialogHost.WaitForClosed();

        await Assert.That(await tabItem1.GetIsSelected()).IsTrue();
        await Assert.That(await tabItem2.GetIsSelected()).IsFalse();
    }

    [Test]
    [Description("Issue 3094")]
    public async Task DialogHost_ChangesSelectedRailItem_DoesNotPerformRailChangeWhenRestoringFocus()
    {
        IVisualElement<Grid> rootGrid = (await LoadUserControl<RestoreFocus>()).As<Grid>();
        IVisualElement<DialogHost> dialogHost = await rootGrid.GetElement<DialogHost>("DialogHost");
        IVisualElement<TabItem> railItem1 = await rootGrid.GetElement<TabItem>("RailItem1");
        IVisualElement<TabItem> railItem2 = await rootGrid.GetElement<TabItem>("RailItem2");
        IVisualElement<Button> navigateHomeButton = await rootGrid.GetElement<Button>("NavigateHomeButton");

        // Select TabItem2
        await railItem2.LeftClick();

        // Open menu
        IVisualElement<MenuItem> menuItem1 = await rootGrid.GetElement<MenuItem>("MenuItem1");
        await menuItem1.LeftClick();
        await Task.Delay(1000, TestContext.Current!.Execution.CancellationToken); // Wait for menu to open
        IVisualElement<MenuItem> menuItem2 = await rootGrid.GetElement<MenuItem>("MenuItem2");
        await menuItem2.LeftClick();
        await dialogHost.WaitForOpened();

        // Click navigate button
        await navigateHomeButton.LeftClick();
        await dialogHost.WaitForClosed();

        await Assert.That(await railItem1.GetIsSelected()).IsTrue();
        await Assert.That(await railItem2.GetIsSelected()).IsFalse();
    }

    [Test]
    [Description("Issue 3094")]
    public async Task DialogHost_ChangesSelectedTabItem_DoesNotPerformTabChangeWhenRestoreFocusIsDisabled()
    {
        IVisualElement<Grid> rootGrid = (await LoadUserControl<RestoreFocusDisabled>()).As<Grid>();
        IVisualElement<DialogHost> dialogHost = await rootGrid.GetElement<DialogHost>("DialogHost");
        IVisualElement<TabItem> tabItem1 = await rootGrid.GetElement<TabItem>("TabItem1");
        IVisualElement<TabItem> tabItem2 = await rootGrid.GetElement<TabItem>("TabItem2");
        IVisualElement<Button> navigateHomeButton = await rootGrid.GetElement<Button>("NavigateHomeButton");

        // Select TabItem2
        await tabItem2.LeftClick();

        // Open menu
        IVisualElement<MenuItem> menuItem1 = await rootGrid.GetElement<MenuItem>("MenuItem1");
        await menuItem1.LeftClick();
        await Task.Delay(1000, TestContext.Current!.Execution.CancellationToken); // Wait for menu to open
        IVisualElement<MenuItem> menuItem2 = await rootGrid.GetElement<MenuItem>("MenuItem2");
        await menuItem2.LeftClick();
        await dialogHost.WaitForOpened();

        // Click navigate button
        await navigateHomeButton.LeftClick();
        await dialogHost.WaitForClosed();

        await Assert.That(await tabItem1.GetIsSelected()).IsTrue();
        await Assert.That(await tabItem2.GetIsSelected()).IsFalse();
    }

    [Test]
    [Description("Issue 3094")]
    public async Task DialogHost_ChangesSelectedRailItem_DoesNotPerformRailChangeWhenRestoreFocusIsDisabled()
    {
        IVisualElement<Grid> rootGrid = (await LoadUserControl<RestoreFocusDisabled>()).As<Grid>();
        IVisualElement<DialogHost> dialogHost = await rootGrid.GetElement<DialogHost>("DialogHost");
        IVisualElement<TabItem> railItem1 = await rootGrid.GetElement<TabItem>("RailItem1");
        IVisualElement<TabItem> railItem2 = await rootGrid.GetElement<TabItem>("RailItem2");
        IVisualElement<Button> navigateHomeButton = await rootGrid.GetElement<Button>("NavigateHomeButton");

        // Select TabItem2
        await railItem2.LeftClick();

        // Open menu
        IVisualElement<MenuItem> menuItem1 = await rootGrid.GetElement<MenuItem>("MenuItem1");
        await menuItem1.LeftClick();
        await Task.Delay(1000, TestContext.Current!.Execution.CancellationToken); // Wait for menu to open
        IVisualElement<MenuItem> menuItem2 = await rootGrid.GetElement<MenuItem>("MenuItem2");
        await menuItem2.LeftClick();
        await dialogHost.WaitForOpened();

        // Click navigate button
        await navigateHomeButton.LeftClick();
        await dialogHost.WaitForClosed();

        await Assert.That(await railItem1.GetIsSelected()).IsTrue();
        await Assert.That(await railItem2.GetIsSelected()).IsFalse();
    }

    [Test]
    [Description("Issue 3450")]
    public async Task DialogHost_WithComboBox_CanSelectItem()
    {
        IVisualElement<DialogHost> dialogHost = (await LoadUserControl<WithComboBox>()).As<DialogHost>();
        await dialogHost.WaitForOpened();

        var comboBox = await dialogHost.GetElement<ComboBox>("TargetedPlatformComboBox");
        // The dialog's open animation and its initial focus are scheduled separately.
        await Wait.For(async () => await Assert.That(await comboBox.GetIsKeyboardFocusWithin()).IsTrue());

        await comboBox.LeftClick();
        await Wait.For(async () => await Assert.That(await comboBox.GetIsDropDownOpen()).IsTrue());

        var item = await Wait.For(() => comboBox.GetElement<ComboBoxItem>("TargetItem"));
        await Wait.For(async () =>
        {
            await Assert.That(await item.GetIsVisible()).IsTrue();
            await Assert.That(await item.GetActualHeight()).IsGreaterThan(0);
        });
        await item.LeftClick();

        await Wait.For(async () =>
        {
            var index = await comboBox.GetSelectedIndex();
            await Assert.That(index).IsEqualTo(1);
        });
    }

    [Test]
    [Description("Issue 4027")]
    [Arguments("", new[] { Key.Tab })]
    [Arguments("", new[] { Key.LeftShift, Key.Tab })]
    [Arguments("MaterialDesignEmbeddedDialogHost", new[] { Key.Tab })]
    [Arguments("MaterialDesignEmbeddedDialogHost", new[] { Key.LeftShift, Key.Tab })]
    public async Task DialogHost_TrapsFocusInsidePopup_WhenTabbing(string dialogHostStyle, Key[] inputActions)
    {
        await using var recorder = new TestRecorder(App);

        var dialogHost = await LoadXaml<DialogHost>("""
    <materialDesign:DialogHost>
        <Grid>
            <StackPanel>
                <TextBox />
                <Button x:Name="btnOpenDialog"
                        Content="Open dialog"
                        Command="{x:Static materialDesign:DialogHost.OpenDialogCommand}" />
            </StackPanel>
        </Grid>

        <materialDesign:DialogHost.DialogContent>
            <StackPanel Width="300">
                <TextBox x:Name="TextBoxOne" />
                <TextBox x:Name="TextBoxTwo" />
            </StackPanel>
        </materialDesign:DialogHost.DialogContent>
    </materialDesign:DialogHost>
    """);

        if (!string.IsNullOrEmpty(dialogHostStyle))
        {
            await dialogHost.RemoteExecute(SetDialogHostStyle, dialogHostStyle);
        }

        var openDialogButton = await dialogHost.GetElement<Button>("btnOpenDialog");
        var textBoxOne = await dialogHost.GetElement<TextBox>("TextBoxOne");
        var textBoxTwo = await dialogHost.GetElement<TextBox>("TextBoxTwo");

        await openDialogButton.LeftClick();

        // By default the first focusable element should be focused
        await Wait.For(async () => await Assert.That(await textBoxOne.GetIsFocused()).IsTrue());

        await textBoxOne.SendInput(new KeyboardInput(inputActions));

        await Wait.For(async () => await Assert.That(await textBoxTwo.GetIsFocused()).IsTrue());

        await textBoxTwo.SendInput(new KeyboardInput(inputActions));

        await Wait.For(async () => await Assert.That(await textBoxOne.GetIsFocused()).IsTrue());

        recorder.Success();
    }

    [Test]
    [Description("Issue 4097")]
    [MethodDataSource(nameof(DialogHostStyles))]
    public async Task DialogHost_WithTransitionsDisabled_FocusesDialogWithoutWaitingForTransition(string? dialogHostStyle)
    {
        await using var recorder = new TestRecorder(App);

        var dialogHost = await LoadXaml<DialogHost>("""
    <materialDesign:DialogHost materialDesign:TransitionAssist.DisableTransitions="True">
        <materialDesign:DialogHost.DialogContent>
            <TextBox x:Name="DialogTextBox" Width="200" />
        </materialDesign:DialogHost.DialogContent>
    </materialDesign:DialogHost>
    """);

        if (!string.IsNullOrEmpty(dialogHostStyle))
        {
            await dialogHost.RemoteExecute(SetDialogHostStyle, dialogHostStyle);
        }

        string? focusedElementName = await dialogHost.RemoteExecute(OpenAndGetFocusedElementName);

        await Assert.That(focusedElementName).IsEqualTo("DialogTextBox");

        recorder.Success();

        static async Task<string?> OpenAndGetFocusedElementName(DialogHost dialogHost)
        {
            // Opened and closed once first, so the check below does not include loading the templates
            dialogHost.IsOpen = true;
            await Task.Delay(500);
            dialogHost.IsOpen = false;
            await Task.Delay(500);

            dialogHost.IsOpen = true;
            // Well within the 300 ms the dialog host waits for when there is a transition
            await Task.Delay(100);
            return (Keyboard.FocusedElement as FrameworkElement)?.Name;
        }
    }

    [Test]
    [Description("Issue 4097")]
    [MethodDataSource(nameof(DialogHostStyles))]
    public async Task DialogHost_FocusMovedInsideDialogWhileOpening_IsKept(string? dialogHostStyle)
    {
        await using var recorder = new TestRecorder(App);

        var dialogHost = await LoadXaml<DialogHost>("""
    <materialDesign:DialogHost>
        <materialDesign:DialogHost.DialogContent>
            <StackPanel Width="300">
                <TextBox x:Name="TextBoxOne" />
                <TextBox x:Name="TextBoxTwo" />
            </StackPanel>
        </materialDesign:DialogHost.DialogContent>
    </materialDesign:DialogHost>
    """);

        if (!string.IsNullOrEmpty(dialogHostStyle))
        {
            await dialogHost.RemoteExecute(SetDialogHostStyle, dialogHostStyle);
        }

        string? focusedElementName = await dialogHost.RemoteExecute(OpenFocusSecondTextBoxAndWait);

        await Assert.That(focusedElementName).IsEqualTo("TextBoxTwo");

        recorder.Success();

        static async Task<string?> OpenFocusSecondTextBoxAndWait(DialogHost dialogHost)
        {
            dialogHost.IsOpen = true;
            await Task.Delay(50);

            // As when the user clicks the second TextBox right after the dialog appears
            var content = (Panel)dialogHost.DialogContent!;
            Keyboard.Focus(content.Children[1]);

            // Past the delay after which the dialog host moves the focus into the dialog
            await Task.Delay(800);
            return (Keyboard.FocusedElement as FrameworkElement)?.Name;
        }
    }

    [Test]
    [DoesNotRequireInteraction]
    [Description("Issue 3804")]
    public async Task DialogHost_CanOpenDialog_FromWindowConstructor()
    {
        await App.InitializeWithMaterialDesign();
        IWindow window = await App.CreateWindow<OpenDialogInConstructorWindow>();
        var dialogHost = await window.GetElement<DialogHost>();

        await Assert.That(await dialogHost.GetIsOpen()).IsTrue();
    }

    [Test]
    [Description("Issue 3434")]
    [MethodDataSource(nameof(DialogHostStyles))]
    public async Task DialogHost_WhenWindowStateChanges_FocusedElementStaysFocused(string? styleName)
    {
        await using var recorder = new TestRecorder(App);

        var dialogHost = (await LoadUserControl<WithMultipleTextBoxes>()).As<DialogHost>();
        if (styleName is not null)
        {
            await dialogHost.RemoteExecute(SetDialogHostStyle, styleName);
        }
        await dialogHost.WaitForOpened();

        // Select the second TextBox
        var tbTwo = await dialogHost.GetElement<TextBox>("TextBoxTwo");
        await tbTwo.MoveKeyboardFocus();
        await Assert.That(await tbTwo.GetIsFocused()).IsTrue();

        await dialogHost.RemoteExecute(SetStateOfParentWindow, WindowState.Minimized);
        await Task.Delay(400);
        await dialogHost.RemoteExecute(SetStateOfParentWindow, WindowState.Normal);
        await Task.Delay(400);

        // After changing state of the window the previously focused element should be focused again
        await Assert.That(await tbTwo.GetIsFocused()).IsTrue();
        recorder.Success();
    }

    [Test]
    [Description("Issue 3434")]
    [MethodDataSource(nameof(DialogHostStyles))]
    public async Task DialogHost_WhenWindowStateChanges_FocusOutsideDialogStaysOutside(string? styleName)
    {
        await using var recorder = new TestRecorder(App);

        var grid = await LoadXaml<Grid>("""
            <Grid>
              <Grid.ColumnDefinitions>
                <ColumnDefinition />
                <ColumnDefinition />
              </Grid.ColumnDefinitions>
              <TextBox x:Name="OutsideTextBox" VerticalAlignment="Center" />
              <materialDesign:DialogHost x:Name="DialogHost" Grid.Column="1" IsOpen="True">
                <materialDesign:DialogHost.DialogContent>
                  <TextBox x:Name="InsideTextBox" MinWidth="200" />
                </materialDesign:DialogHost.DialogContent>
              </materialDesign:DialogHost>
            </Grid>
            """);
        var dialogHost = await grid.GetElement<DialogHost>("DialogHost");
        if (styleName is not null)
        {
            await dialogHost.RemoteExecute(SetDialogHostStyle, styleName);
        }
        await dialogHost.WaitForOpened();

        var insideTextBox = await dialogHost.GetElement<TextBox>("InsideTextBox");
        var outsideTextBox = await grid.GetElement<TextBox>("OutsideTextBox");
        await insideTextBox.MoveKeyboardFocus();
        await Assert.That(await insideTextBox.GetIsFocused()).IsTrue();
        await outsideTextBox.MoveKeyboardFocus();
        await Assert.That(await outsideTextBox.GetIsFocused()).IsTrue();

        await dialogHost.RemoteExecute(SetStateOfParentWindow, WindowState.Minimized);
        await Task.Delay(400);
        await dialogHost.RemoteExecute(SetStateOfParentWindow, WindowState.Normal);
        await Task.Delay(400);

        // Focus was outside the dialog before minimizing, so it must not be moved into the dialog
        await Assert.That(await outsideTextBox.GetIsFocused()).IsTrue();
        recorder.Success();
    }

    private static object SetStateOfParentWindow(DialogHost dialogHost, WindowState state)
    {
        var window = Window.GetWindow(dialogHost);
        window.WindowState = state;
        return null!;
    }

    private static object SetDialogHostStyle(DialogHost dialogHost, string styleName)
    {
        var style = (Style)dialogHost.FindResource(styleName);
        dialogHost.Style = style;
        return null!;
    }
}
