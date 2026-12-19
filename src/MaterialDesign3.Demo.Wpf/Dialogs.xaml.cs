using System.Diagnostics;
using System.Threading;
using MaterialDesign3Demo.Domain;
using MaterialDesignThemes.Wpf;

namespace MaterialDesign3Demo;

public partial class Dialogs
{
    public Dialogs()
    {
        DataContext = new DialogsViewModel();
        InitializeComponent();
    }

    private bool _muted;

    private void ConfirmationHost_OnDialogClosed(object sender, DialogClosedEventArgs args)
    {
        if (args.Parameter is not "Confirm") return;
        _muted = !_muted;
        ConfirmationResult.Text = _muted ? "Notifications muted" : "Notifications on";
        ConfirmationTitle.Text = _muted ? "Unmute notifications?" : "Mute notifications?";
        ConfirmButton.Content = _muted ? "Unmute" : "Mute";
    }

    private void RenameHost_OnDialogOpened(object sender, DialogOpenedEventArgs args)
    {
        FolderNameInput.Text = FolderName.Text;
        FolderNameInput.SelectAll();
    }

    private void RenameHost_OnDialogClosed(object sender, DialogClosedEventArgs args)
    {
        if (args.Parameter is "Save" && !string.IsNullOrWhiteSpace(FolderNameInput.Text))
            FolderName.Text = FolderNameInput.Text.Trim();
    }

    private void Sample1_DialogHost_OnDialogClosing(object sender, DialogClosingEventArgs eventArgs)
    {
        Debug.WriteLine($"SAMPLE 1: Closing dialog with parameter: {eventArgs.Parameter ?? string.Empty}");

        //you can cancel the dialog close:
        //eventArgs.Cancel();

        if (!Equals(eventArgs.Parameter, true))
            return;

        if (!string.IsNullOrWhiteSpace(FruitTextBox.Text))
            FruitListBox.Items.Add(FruitTextBox.Text.Trim());
    }

    // Used for DialogHost.DialogClosingAttached
    private async void Sample2_DialogHost_OnDialogClosing(object sender, DialogClosingEventArgs eventArgs)
    {
        Debug.WriteLine($"{DateTime.Now.TimeOfDay} SAMPLE 2: Closing dialog with parameter: {eventArgs.Parameter ?? string.Empty}");
        await eventArgs.Session.DialogHost.WaitForClosed();
        Debug.WriteLine($"{DateTime.Now.TimeOfDay} SAMPLE 2: Closed dialog with parameter: {eventArgs.Parameter ?? string.Empty}");
    }

    private void Sample5_DialogHost_OnDialogClosing(object sender, DialogClosingEventArgs eventArgs)
    {
        Debug.WriteLine($"SAMPLE 5: Closing dialog with parameter: {eventArgs.Parameter ?? string.Empty}");

        //you can cancel the dialog close:
        //eventArgs.Cancel();

        if (!Equals(eventArgs.Parameter, true))
            return;

        if (!string.IsNullOrWhiteSpace(AnimalTextBox.Text))
            AnimalListBox.Items.Add(AnimalTextBox.Text.Trim());
    }
}
