using System.Diagnostics;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using MaterialDesignColors;

namespace MaterialDesignThemes.Wpf.Tests;

public class ThemeTransitionTests
{
    private const string BrushKey = "MaterialDesign.Brush.Primary";
    private static readonly TimeSpan Transition = TimeSpan.FromMilliseconds(300);

    [Test, STAThreadExecutor]
    public async Task ByDefault_BrushesAreSwitchedInstantlyAndFrozen()
    {
        ResourceDictionary dictionary = CreateDictionary(Colors.White);

        dictionary.SetTheme(CreateTheme(Colors.Black, TimeSpan.Zero));

        await Assert.That(GetBrush(dictionary).Color).IsEqualTo(Colors.Black);
        await Assert.That(GetBrush(dictionary).IsFrozen).IsTrue();
    }

    [Test, STAThreadExecutor]
    public async Task WithTransitionDuration_InitialBrushesAreFrozen()
    {
        var dictionary = new ResourceDictionary();

        dictionary.SetTheme(CreateTheme(Colors.White, Transition));

        await Assert.That(GetBrush(dictionary).Color).IsEqualTo(Colors.White);
        await Assert.That(GetBrush(dictionary).IsFrozen).IsTrue();
    }

    [Test, STAThreadExecutor]
    public async Task WithTransitionDuration_BrushFadesThenFreezesInPlace()
    {
        ResourceDictionary dictionary = CreateDictionary(Colors.White);

        dictionary.SetTheme(CreateTheme(Colors.Black, Transition));
        SolidColorBrush brush = GetBrush(dictionary);
        bool frozenAtStart = brush.IsFrozen;
        bool sawIntermediateColor = PumpUntil(() => brush.Color != Colors.White && brush.Color != Colors.Black);
        bool allFrozen = PumpUntil(() => AllBrushesFrozen(dictionary));

        await Assert.That(frozenAtStart).IsFalse();
        await Assert.That(sawIntermediateColor).IsTrue();
        await Assert.That(allFrozen).IsTrue();
        await Assert.That(brush.Color).IsEqualTo(Colors.Black);
        await Assert.That(GetBrush(dictionary)).IsSameReferenceAs(brush);
    }

    [Test, STAThreadExecutor]
    public async Task WhenReversedMidFade_BrushContinuesFromCurrentColor()
    {
        ResourceDictionary dictionary = CreateDictionary(Colors.White);
        dictionary.SetTheme(CreateTheme(Colors.Black, Transition));
        SolidColorBrush brush = GetBrush(dictionary);
        PumpUntil(() => brush.Color != Colors.White);
        Color colorBeforeReversing = brush.Color;

        dictionary.SetTheme(CreateTheme(Colors.White, Transition));
        Color colorAfterReversing = brush.Color;
        bool allFrozen = PumpUntil(() => AllBrushesFrozen(dictionary));

        await Assert.That(colorAfterReversing).IsEqualTo(colorBeforeReversing);
        await Assert.That(allFrozen).IsTrue();
        await Assert.That(GetBrush(dictionary)).IsSameReferenceAs(brush);
        await Assert.That(brush.Color).IsEqualTo(Colors.White);
    }

    [Test, STAThreadExecutor]
    public async Task WhenReversedBeforeFirstFrame_BrushEndsOnLastColor()
    {
        ResourceDictionary dictionary = CreateDictionary(Colors.White);

        dictionary.SetTheme(CreateTheme(Colors.Black, Transition));
        dictionary.SetTheme(CreateTheme(Colors.White, Transition));
        bool allFrozen = PumpUntil(() => AllBrushesFrozen(dictionary));

        await Assert.That(allFrozen).IsTrue();
        await Assert.That(GetBrush(dictionary).Color).IsEqualTo(Colors.White);
    }

    [Test, STAThreadExecutor]
    public async Task WhenTransitionIsDisabledMidFade_BrushIsSwitchedInstantly()
    {
        ResourceDictionary dictionary = CreateDictionary(Colors.White);
        dictionary.SetTheme(CreateTheme(Colors.Black, Transition));

        dictionary.SetTheme(CreateTheme(Colors.Red, TimeSpan.Zero));

        await Assert.That(GetBrush(dictionary).Color).IsEqualTo(Colors.Red);
        await Assert.That(GetBrush(dictionary).IsFrozen).IsTrue();
    }

    [Test, STAThreadExecutor]
    public async Task WhenBrushWasSuppliedUnfrozen_ItIsAnimatedInPlaceAndStaysUnfrozen()
    {
        var brush = new SolidColorBrush(Colors.White);
        ResourceDictionary dictionary = CreateDictionary(Colors.White);
        dictionary[BrushKey] = brush;

        dictionary.SetTheme(CreateTheme(Colors.Black, TimeSpan.Zero));
        bool completed = PumpUntil(() => brush.Color == Colors.Black);

        await Assert.That(completed).IsTrue();
        await Assert.That(GetBrush(dictionary)).IsSameReferenceAs(brush);
        await Assert.That(brush.IsFrozen).IsFalse();
    }

    [Test, STAThreadExecutor]
    public async Task ThemeDictionaries_PassTransitionDurationToTheme()
    {
        var bundledTheme = new BundledTheme
        {
            BaseTheme = BaseTheme.Light,
            PrimaryColor = PrimaryColor.Purple,
            SecondaryColor = SecondaryColor.Lime,
            TransitionDuration = Transition
        };
        var customColorTheme = new CustomColorTheme
        {
            BaseTheme = BaseTheme.Light,
            PrimaryColor = Colors.Fuchsia,
            SecondaryColor = Colors.Lime,
            TransitionDuration = Transition
        };

        await Assert.That(bundledTheme.GetTheme().TransitionDuration).IsEqualTo(Transition);
        await Assert.That(customColorTheme.GetTheme().TransitionDuration).IsEqualTo(Transition);
    }

    private static Theme CreateTheme(Color primary, TimeSpan transitionDuration)
    {
        // The base theme follows the primary color, so the generated brushes change as well
        Theme theme = Theme.Create(primary == Colors.White ? BaseTheme.Light : BaseTheme.Dark, primary, Colors.Lime);
        theme.TransitionDuration = transitionDuration;
        return theme;
    }

    private static ResourceDictionary CreateDictionary(Color primary)
    {
        var dictionary = new ResourceDictionary();
        dictionary.SetTheme(CreateTheme(primary, TimeSpan.Zero));
        return dictionary;
    }

    private static SolidColorBrush GetBrush(ResourceDictionary dictionary) => (SolidColorBrush)dictionary[BrushKey];

    private static bool AllBrushesFrozen(ResourceDictionary dictionary)
        => dictionary.Values.OfType<SolidColorBrush>().All(x => x.IsFrozen);

    // Animations only advance while the dispatcher is running and there is a window to render, it can stay hidden
    private static bool PumpUntil(Func<bool> condition)
    {
        using var window = new HwndSource(new HwndSourceParameters { WindowStyle = 0 });
        var frame = new DispatcherFrame();
        var stopwatch = Stopwatch.StartNew();
        bool result = false;
        var timer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(5) };
        timer.Tick += (_, _) =>
        {
            result = condition();
            frame.Continue = !result && stopwatch.Elapsed < TimeSpan.FromSeconds(5);
        };
        timer.Start();
        Dispatcher.PushFrame(frame);
        timer.Stop();
        return result;
    }
}
