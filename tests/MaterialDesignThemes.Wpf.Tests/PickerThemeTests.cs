using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Threading;
using MaterialColorUtilities;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class PickerThemeTests
{
    [Test]
    public async Task PickersFollowThemeChangesAndKeepNavigation()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign3.Defaults.xaml");
        var panel = new StackPanel();
        panel.Resources.MergedDictionaries.Add(styles);
        var date = new DatePicker { Style = (Style)styles["MaterialDesignFilledDatePicker"] };
        var time = new TimePicker();
        var calendar = new Calendar { SelectedDate = DateTime.Today };
        var clock = new Clock { Time = DateTime.Today.AddHours(15), Is24Hours = true, DisplayAutomation = ClockDisplayAutomation.ToSeconds };
        panel.Children.Add(date);
        panel.Children.Add(time);
        panel.Children.Add(calendar);
        panel.Children.Add(clock);
        var colors = new MaterialDynamicColors();
        var seed = Hct.FromInt(ColorUtils.ArgbFromColor(Colors.Indigo));

        void Layout()
        {
            panel.Measure(new Size(600, 1400));
            panel.Arrange(new Rect(panel.DesiredSize));
            panel.Dispatcher.Invoke(() => { }, DispatcherPriority.DataBind);
        }

        foreach (var mode in new[] { BaseTheme.Light, BaseTheme.Dark })
        {
            panel.Resources.SetTheme(Theme.Create(mode, Colors.Indigo, Colors.Lime));
            var scheme = new SchemeTonalSpot(seed, mode == BaseTheme.Dark, 0);
            Layout();
            await Assert.That(date.CalendarStyle).IsEqualTo((Style)styles["MaterialDesignDatePickerCalendarPortrait"]);
            await Assert.That(time.ClockStyle).IsEqualTo((Style)styles["MaterialDesignClock"]);
            var input = (DatePickerTextBox)date.Template.FindName("PART_TextBox", date);
            await Assert.That(((SolidColorBrush)input.Background).Color).IsEqualTo(colors.SurfaceContainerHighest.GetColor(scheme));
            await Assert.That(((SolidColorBrush)time.BorderBrush).Color).IsEqualTo(colors.Outline.GetColor(scheme));
            await Assert.That(((SolidColorBrush)calendar.Background).Color).IsEqualTo(colors.SurfaceContainerHigh.GetColor(scheme));
            await Assert.That(((SolidColorBrush)clock.Background).Color).IsEqualTo(colors.SurfaceContainerHigh.GetColor(scheme));

            var item = (CalendarItem)calendar.Template.FindName("PART_CalendarItem", calendar);
            var month = (Grid)item.Template.FindName("PART_MonthView", item);
            var year = (Grid)item.Template.FindName("PART_YearView", item);
            var selectedDay = month.Children.OfType<CalendarDayButton>().Single(b => b.IsSelected);
            await Assert.That(((SolidColorBrush)selectedDay.Background).Color).IsEqualTo(colors.Primary.GetColor(scheme));
            await Assert.That(((SolidColorBrush)selectedDay.Foreground).Color).IsEqualTo(colors.OnPrimary.GetColor(scheme));
            foreach (var view in new[] { CalendarMode.Year, CalendarMode.Decade, CalendarMode.Month })
            {
                calendar.DisplayMode = view;
                Layout();
                await Assert.That(month.Visibility).IsEqualTo(view == CalendarMode.Month ? Visibility.Visible : Visibility.Collapsed);
                await Assert.That(year.Visibility).IsEqualTo(view == CalendarMode.Month ? Visibility.Collapsed : Visibility.Visible);
            }

            var hours = (Canvas)clock.Template.FindName(Clock.HoursCanvasPartName, clock);
            var numbers = hours.Children.OfType<ClockItemButton>().ToArray();
            await Assert.That(numbers.Length).IsEqualTo(24);
            var selectedHour = numbers.Single(b => b.IsChecked == true);
            await Assert.That(((SolidColorBrush)selectedHour.Background).Color).IsEqualTo(colors.Primary.GetColor(scheme));
            clock.DisplayMode = ClockDisplayMode.Seconds;
            Layout();
            await Assert.That(hours.Visibility).IsEqualTo(Visibility.Collapsed);
            var seconds = (Canvas)clock.Template.FindName(Clock.SecondsCanvasPartName, clock);
            await Assert.That(seconds.Visibility).IsEqualTo(Visibility.Visible);
            clock.DisplayMode = ClockDisplayMode.Hours;
        }
    }

    [Test]
    public async Task MaterialDesign2KeepsClassicPickerDefaults()
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml");
        var date = new DatePicker { Style = (Style)styles["MaterialDesignFilledDatePicker"] };
        var time = new TimePicker { Style = (Style)styles["MaterialDesignOutlinedTimePicker"] };
        var clock = new Clock { Style = (Style)styles["MaterialDesignClock"] };
        await Assert.That(date.Padding).IsEqualTo(Constants.FilledTextBoxDefaultPadding);
        await Assert.That(time.Padding).IsEqualTo(Constants.OutlinedTextBoxDefaultPadding);
        await Assert.That(clock.CornerRadius).IsEqualTo(new CornerRadius(2));
        await Assert.That(styles["MaterialDesign3.PickerButton"]).IsNull();
    }
}
