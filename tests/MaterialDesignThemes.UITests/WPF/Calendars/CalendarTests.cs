using System.Threading;

namespace MaterialDesignThemes.UITests.WPF.Calendars;

public class CalendarTests : TestBase
{
    public CalendarTests()
    {
        AttachedDebuggerToRemoteProcess = false;
    }

    [Test]
    public async Task CalendarDayButton_WithFocus_DoesNotCaptureTheMouseByDefault()
    {
        //Arrange
        IVisualElement<DialogHost> dialogHost = await LoadXaml<DialogHost>("""
            <materialDesign:DialogHost>
              <Button
                x:Name="OpenDialogButton"
                Margin="8,0,0,0"
                Command="{x:Static materialDesign:DialogHost.OpenDialogCommand}"
                Content="Open Dialog">
                <Button.CommandParameter>
                  <Grid>
                    <Grid.RowDefinitions>
                      <RowDefinition
                        Height="Auto" />
                      <RowDefinition
                        Height="Auto" />
                    </Grid.RowDefinitions>
                    <Viewbox
                      Width="300"
                      Stretch="Uniform">
                      <Calendar
                        x:Name="Calendar"
                        Margin="-1,-4,-1,0" />
                    </Viewbox>
                    <StackPanel
                      Grid.Row="1"
                      Margin="8"
                      HorizontalAlignment="Right"
                      Orientation="Horizontal">
                      <Button
                        Command="{x:Static materialDesign:DialogHost.CloseDialogCommand}"
                        CommandParameter="0"
                        Content="CANCEL"
                        Style="{StaticResource MaterialDesignFlatButton}" />
                      <Button
                        Command="{x:Static materialDesign:DialogHost.CloseDialogCommand}"
                        CommandParameter="1"
                        Content="OK"
                        Style="{StaticResource MaterialDesignFlatButton}" />
                    </StackPanel>
                  </Grid>
                </Button.CommandParameter>
              </Button>
            </materialDesign:DialogHost>
            """);

        var button = await dialogHost.GetElement<Button>("OpenDialogButton");
        await button.LeftClick();
        await dialogHost.RemoteExecute(WaitForOpenedCompletion);
        await Assert.That(dialogHost.GetIsOpen()).IsTrue();

        IVisualElement<Popup> popup = await dialogHost.GetElement<Popup>();
        IVisualElement<Calendar> calendar = await popup.GetElement<Calendar>("Calendar");
        IVisualElement<CalendarDayButton> firstItem = await calendar.GetElement<CalendarDayButton>("[Content=1]");
        await firstItem.LeftClick();

        IVisualElement<Button> okButton = await popup.GetElement<Button>("[Content=OK]");
        await okButton.LeftClick();
        await dialogHost.RemoteExecute(WaitForClosedCompletion);

        await Assert.That(dialogHost.GetIsOpen()).IsFalse();

        static async Task WaitForOpenedCompletion(DialogHost dialogHost)
        {
            CancellationTokenSource cts = new(TimeSpan.FromSeconds(30));
            Task wait = dialogHost.WaitForOpened(cts.Token);
            await wait;
        }

        static async Task WaitForClosedCompletion(DialogHost dialogHost)
        {
            CancellationTokenSource cts = new(TimeSpan.FromSeconds(30));
            Task wait = dialogHost.WaitForClosed(cts.Token);
            await wait;
        }
    }
}
