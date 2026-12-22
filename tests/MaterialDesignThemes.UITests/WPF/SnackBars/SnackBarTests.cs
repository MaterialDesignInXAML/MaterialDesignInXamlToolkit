namespace MaterialDesignThemes.UITests.WPF.SnackBars;

public class SnackBarTests : TestBase
{
    [Test]
    [DoesNotRequireInteraction]
    [Description("Issue 4152")]
    public async Task SnackBarMessage_WithoutSnackBar_RendersWithActionButtonDockedRight()
    {
        IVisualElement<SnackbarMessage> message = await LoadXaml<SnackbarMessage>("""
            <materialDesign:SnackbarMessage Content="Saved" />
            """);

        IVisualElement<TextBlock> textBlock = await message.GetElement<TextBlock>();
        IVisualElement<Button> actionButton = await message.GetElement<Button>("PART_ActionButton");

        await Assert.That(await textBlock.GetText()).IsEqualTo("Saved");
        await Assert.That(await actionButton.RemoteExecute(GetDock)).IsEqualTo(Dock.Right);

        static Dock GetDock(Button button) => DockPanel.GetDock(button);
    }

    [Test]
    [DoesNotRequireInteraction]
    [Description("Issue 1223")]
    public async Task SnackBar_WithFontSizeAndWeight_AffectsDisplayedMessage()
    {
        //Arrange
        IVisualElement<Snackbar> snackBar = await LoadXaml<Snackbar>("""
            <materialDesign:Snackbar
                IsActive="True"
                Message="Message"
                FontSize="14"
                FontWeight="Bold"/>
            """);

        IVisualElement<TextBlock> textBlock = await snackBar.GetElement<TextBlock>();

        // Assert
        await Assert.That(await textBlock.GetFontSize()).IsEqualTo(14);
        await Assert.That(await textBlock.GetFontWeight()).IsEqualTo(FontWeights.Bold);
    }
}
