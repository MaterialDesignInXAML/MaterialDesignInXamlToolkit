using System.Windows.Media;

namespace MaterialDesignThemes.Wpf.Tests;

[TestExecutor<STAThreadExecutor>]
public class PasswordBoxTests
{
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task ReplacingLoadedRevealTemplatePreservesPasswordAndFocus(bool revealed)
    {
        var styles = MdixHelper.GetResourceDictionary("MaterialDesign2.Defaults.xaml");
        var field = new PasswordBox { Style = (Style)styles["MaterialDesignOutlinedRevealPasswordBox"] };
        var sibling = new TextBox();
        var panel = new StackPanel { Children = { field, sibling } };
        var window = new Window { Content = panel, ShowActivated = false, ShowInTaskbar = false, Opacity = 0 };
        window.Resources.MergedDictionaries.Add(styles);
        window.Resources.SetTheme(Theme.Create(BaseTheme.Light, Colors.Indigo, Colors.Lime));
        try
        {
            window.Show();
            field.Password = "sample";
            if (revealed)
                PasswordBoxAssist.SetIsPasswordRevealed(field, true);
            window.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
            window.UpdateLayout();
            var editor = (TextBox)field.Template.FindName("RevealPasswordTextBox", field);
            await Assert.That(editor.IsVisible).IsEqualTo(revealed);

            await Assert.That(sibling.Focus()).IsTrue();
            field.SetResourceReference(FrameworkElement.StyleProperty, "MaterialDesignOutlinedPasswordBox");
            window.UpdateLayout();
            await Assert.That(editor.IsVisible).IsFalse();
            await Assert.That(sibling.IsKeyboardFocused).IsTrue();
            await Assert.That(field.Password).IsEqualTo("sample");
        }
        finally
        {
            window.Close();
        }
    }
}
