using System.ComponentModel;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class ToggleButtonTests
{
    [Test]
    [Description("Issue 2133")]
    [Arguments("MaterialDesignTheme.ToggleButton.xaml")]
    [Arguments("MaterialDesign3.ToggleButton.xaml")]
    public async Task ActionToggleButton_WhenIndeterminate_FallsBackToUncheckedState(string resourceDictionaryName)
    {
        ResourceDictionary resources = MdixHelper.GetResourceDictionary(resourceDictionaryName);
        ToggleButton toggleButton = new()
        {
            IsThreeState = true,
            Style = (Style)resources["MaterialDesignActionToggleButton"]
        };
        toggleButton.ApplyTemplate();
        Grid templateRoot = toggleButton.GetVisualChildren<Grid>().Single();
        VisualStateGroup checkStates = VisualStateManager.GetVisualStateGroups(templateRoot)
            .Cast<VisualStateGroup>()
            .Single(group => group.Name == "CheckStates");

        toggleButton.IsChecked = true;
        await Assert.That(checkStates.CurrentState.Name).IsEqualTo("Checked");

        toggleButton.IsChecked = null;
        await Assert.That(checkStates.CurrentState.Name).IsEqualTo("Unchecked");

        toggleButton.IsChecked = true;
        await Assert.That(checkStates.CurrentState.Name).IsEqualTo("Checked");
    }
}
