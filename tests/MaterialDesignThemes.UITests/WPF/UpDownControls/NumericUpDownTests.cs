using System.Windows.Data;
using MaterialDesignThemes.UITests.Samples.UpDownControls;
using MaterialDesignThemes.Wpf.Behaviors;
using Microsoft.Xaml.Behaviors;

namespace MaterialDesignThemes.UITests.WPF.UpDownControls;

public class NumericUpDownTests : TestBase
{
    [Test]
    public async Task NumericButtons_IncreaseAndDecreaseValue()
    {
        var numericUpDown = await LoadXaml<NumericUpDown>("""
        <materialDesign:NumericUpDown Value="1" />
        """);
        var plusButton = await numericUpDown.GetElement<RepeatButton>("PART_IncreaseButton");
        var minusButton = await numericUpDown.GetElement<RepeatButton>("PART_DecreaseButton");
        var textBox = await numericUpDown.GetElement<TextBox>("PART_TextBox");

        await Assert.That(await textBox.GetText()).IsEqualTo("1");
        await Assert.That(await numericUpDown.GetValue()).IsEqualTo(1);

        await plusButton.LeftClick();
        await Wait.For(async () =>
        {
            await Assert.That(await textBox.GetText()).IsEqualTo("2");
            await Assert.That(await numericUpDown.GetValue()).IsEqualTo(2);
        });

        await minusButton.LeftClick();
        await Wait.For(async () =>
        {
            await Assert.That(await textBox.GetText()).IsEqualTo("1");
            await Assert.That(await numericUpDown.GetValue()).IsEqualTo(1);
        });
    }

    [Test]
    public async Task NumericButtons_WithMaximum_DisablesPlusButton()
    {
        var numericUpDown = await LoadXaml<NumericUpDown>("""
        <materialDesign:NumericUpDown Value="1" Maximum="2" />
        """);
        var plusButton = await numericUpDown.GetElement<RepeatButton>("PART_IncreaseButton");
        var minusButton = await numericUpDown.GetElement<RepeatButton>("PART_DecreaseButton");
        var textBox = await numericUpDown.GetElement<TextBox>("PART_TextBox");

        await plusButton.LeftClick();
        await Wait.For(async () =>
        {
            await Assert.That(await textBox.GetText()).IsEqualTo("2");
            await Assert.That(await numericUpDown.GetValue()).IsEqualTo(2);
        });

        await Assert.That(await plusButton.GetIsEnabled()).IsFalse();

        await minusButton.LeftClick();
        await Wait.For(async () =>
        {
            await Assert.That(await textBox.GetText()).IsEqualTo("1");
            await Assert.That(await numericUpDown.GetValue()).IsEqualTo(1);
        });

        await Assert.That(await plusButton.GetIsEnabled()).IsTrue();
    }

    [Test]
    public async Task NumericButtons_WithMinimum_DisablesMinusButton()
    {
        var numericUpDown = await LoadXaml<NumericUpDown>("""
        <materialDesign:NumericUpDown Value="2" Minimum="1" />
        """);
        var plusButton = await numericUpDown.GetElement<RepeatButton>("PART_IncreaseButton");
        var minusButton = await numericUpDown.GetElement<RepeatButton>("PART_DecreaseButton");
        var textBox = await numericUpDown.GetElement<TextBox>("PART_TextBox");

        await minusButton.LeftClick();
        await Wait.For(async () =>
        {
            await Assert.That(await textBox.GetText()).IsEqualTo("1");
            await Assert.That(await numericUpDown.GetValue()).IsEqualTo(1);
        });

        await Assert.That(await minusButton.GetIsEnabled()).IsFalse();

        await plusButton.LeftClick();
        await Wait.For(async () =>
        {
            await Assert.That(await textBox.GetText()).IsEqualTo("2");
            await Assert.That(await numericUpDown.GetValue()).IsEqualTo(2);
        });

        await Assert.That(await minusButton.GetIsEnabled()).IsTrue();
    }

    [Test]
    [DoesNotRequireInteraction]
    public async Task MaxAndMinAssignments_CoerceValueToBeInRange()
    {
        var numericUpDown = await LoadXaml<NumericUpDown>("""
        <materialDesign:NumericUpDown Value="2" />
        """);

        await numericUpDown.SetMaximum(1);
        await Assert.That(await numericUpDown.GetValue()).IsEqualTo(1);

        await numericUpDown.SetMinimum(3);
        await Assert.That(await numericUpDown.GetValue()).IsEqualTo(3);
        await Assert.That(await numericUpDown.GetMaximum()).IsEqualTo(3);

        await numericUpDown.SetMaximum(2);
        await Assert.That(await numericUpDown.GetValue()).IsEqualTo(3);
        await Assert.That(await numericUpDown.GetMinimum()).IsEqualTo(3);
        await Assert.That(await numericUpDown.GetMaximum()).IsEqualTo(3);
    }

    [Test]
    [Description("Issue 3654")]
    public async Task InternalTextBoxIsFocused_WhenGettingKeyboardFocus()
    {
        // Arrange
        var stackPanel = await LoadXaml<StackPanel>("""
        <StackPanel>
          <TextBox />
          <materialDesign:NumericUpDown />
        </StackPanel>
        """);

        var textBox = await stackPanel.GetElement<TextBox>("/TextBox");
        var part_textBox = await stackPanel.GetElement<TextBox>("PART_TextBox");

        // Act
        await textBox.MoveKeyboardFocus();
        await Task.Delay(50, TestContext.Current!.Execution.CancellationToken);
        await textBox.SendInput(new KeyboardInput(Key.Tab));
        await Task.Delay(50, TestContext.Current.Execution.CancellationToken);

        // Assert
        await Assert.That(await textBox.GetIsFocused()).IsFalse();
        await Assert.That(await part_textBox.GetIsFocused()).IsTrue();
    }

    [Test]
    [Skip("Needs XAMLTest 1.2.3 or later")]
    public async Task NumericUpDown_ValueSetGreaterThanMaximum_CoercesToMaximum()
    {
        //Arrange
        var userControl = await LoadUserControl<BoundNumericUpDown>();
        var numericUpDown = await userControl.GetElement<NumericUpDown>();
        var buttonToFocus = await userControl.GetElement<Button>("btnToFocus");

        //Set the current value to the maximum
        await numericUpDown.SetMaximum(10);
        await numericUpDown.SetValue(10);

        //Act
        //Input a number greater than the maximum
        await numericUpDown.MoveKeyboardFocus();
        await numericUpDown.SendKeyboardInput($"99");

        await buttonToFocus.MoveKeyboardFocus();

        //Assert
        //The value and bound property in the VM should be set to the maximum
        await Assert.That(await numericUpDown.GetValue()).IsEqualTo(10);
        var viewModel = await userControl.GetProperty<BoundNumericUpDownViewModel>(nameof(BoundNumericUpDown.ViewModel));
        await Assert.That(viewModel?.Value).IsEqualTo(10);
    }

    [Test]
    [DoesNotRequireInteraction]
    [Arguments(1, false, true)]
    [Arguments(5, true, true)]
    [Arguments(10, true, false)]
    [Description("Issue 3796")]
    public async Task NumericUpDown_WhenValueEqualsMinimum_DisableButtons(int value,
        bool decreaseEnabled, bool increaseEnabled)
    {
        //Arrange
        var numericUpDown = await LoadXaml<NumericUpDown>($"""
        <materialDesign:NumericUpDown Value="{value}" Maximum="10" Minimum="1" />
        """);
        var increaseButton = await numericUpDown.GetElement<RepeatButton>("PART_IncreaseButton");
        var decreaseButton = await numericUpDown.GetElement<RepeatButton>("PART_DecreaseButton");

        //Act

        bool increaseButtonEnabled = await increaseButton.GetIsEnabled();
        bool decreaseButtonEnabled = await decreaseButton.GetIsEnabled();

        //Assert
        await Assert.That(increaseButtonEnabled).IsEqualTo(increaseEnabled);
        await Assert.That(decreaseButtonEnabled).IsEqualTo(decreaseEnabled);
    }

    [Test]
    [Description("Issue 3827")]
    public async Task NumericUpDown_WhenBindingUpdateTriggerIsPropertyChanged_ItUpdatesBeforeLoosingFocus()
    {
        //Arrange
        var numericUpDown = await LoadXaml<NumericUpDown>("""
        <materialDesign:NumericUpDown Tag="{Binding Value, RelativeSource={RelativeSource Self}, UpdateSourceTrigger=PropertyChanged}" Maximum="10" Minimum="1" />
        """);
        
        var textBox = await numericUpDown.GetElement<TextBox>("PART_TextBox");
        //Act
        await textBox.MoveKeyboardFocus();
        await textBox.SendKeyboardInput($"{ModifierKeys.Control}{Key.A}{ModifierKeys.None}4");

        //Act
        object? tag = await numericUpDown.GetTag();

        //Assert
        await Assert.That(tag?.ToString()).IsEqualTo("4");
    }

    [Test]
    [Description("Issue 4061")]
    public async Task NumericUpDown_WhenMinimumIsPositiveNumber_ItAllowsTextToBeChangedWithoutClamping()
    {
        //Arrange
        //NB: Value should be something that is not equal to the minimum
        var numericUpDown = await LoadXaml<NumericUpDown>("""
        <materialDesign:NumericUpDown Tag="{Binding Value, RelativeSource={RelativeSource Self}, UpdateSourceTrigger=PropertyChanged}" Maximum="150" Minimum="60" Value="70" />
        """);

        var textBox = await numericUpDown.GetElement<TextBox>("PART_TextBox");

        //Act
        await textBox.MoveKeyboardFocus();
        await textBox.SendKeyboardInput($"{ModifierKeys.Control}{Key.A}{ModifierKeys.None}8");
        object? firstValue = await numericUpDown.GetTag();
        await textBox.SendKeyboardInput($"7");
        object? secondValue = await numericUpDown.GetTag();

        //Assert
        await Assert.That(firstValue?.ToString()).IsEqualTo("60");
        await Assert.That(secondValue?.ToString()).IsEqualTo("87");
    }

    [Test]
    [Description("Issue 3827")]
    public async Task NumericUpDown_WhenBindingUpdateTriggerIsLostFocus_ItDoesNotUpdateUntilItLoosesFocus()
    {
        //Arrange
        var userControl = await LoadUserControl<BoundNumericUpDown>();
        var numericUpDown = await userControl.GetElement<NumericUpDown>();
        var buttonToFocus = await userControl.GetElement<Button>("btnToFocus");
        await numericUpDown.SetValue(2);

        static void SetBindingToLostFocus(NumericUpDown numericUpDown)
        {
            var binding = new Binding(nameof(NumericUpDown.Value))
            {
                Path = new(nameof(BoundNumericUpDownViewModel.Value)),
                UpdateSourceTrigger = UpdateSourceTrigger.LostFocus
            };
            BindingOperations.SetBinding(numericUpDown, NumericUpDown.ValueProperty, binding);
        }
        await numericUpDown.RemoteExecute(SetBindingToLostFocus);

        var textBox = await numericUpDown.GetElement<TextBox>("PART_TextBox");

        static int GetViewModelValue(NumericUpDown numericUpDown)
        {
            return ((BoundNumericUpDownViewModel)numericUpDown.DataContext).Value;
        }

        //Act
        await textBox.MoveKeyboardFocus();
        await textBox.SendKeyboardInput($"{ModifierKeys.Control}{Key.A}{ModifierKeys.None}4");

        //Act
        int valueBeforeLostFocus = await numericUpDown.RemoteExecute(GetViewModelValue);
        await textBox.SendKeyboardInput($"{Key.Tab}");
        int valueAfterLostFocus = await numericUpDown.RemoteExecute(GetViewModelValue);


        //Assert
        await Assert.That(valueBeforeLostFocus.ToString()).IsEqualTo("2");
        await Assert.That(valueAfterLostFocus.ToString()).IsEqualTo("4");
    }

    [Test]
    [Description("Issue 4132")]
    [DoesNotRequireInteraction]
    public async Task NumericUpDown_WhenBoundValueSetWhileCollapsed_ShowsBoundValueWhenVisible()
    {
        //Arrange
        var userControl = await LoadUserControl<CollapsedBoundNumericUpDown>();
        var numericUpDown = await userControl.GetElement<NumericUpDown>();

        //Act
        // Set the bound value from a background thread, then reveal the control before the binding update is processed
        static async Task LoadValue(NumericUpDown numericUpDown)
        {
            var viewModel = (BoundNumericUpDownViewModel)numericUpDown.DataContext;
            await Task.Run(() => viewModel.Value = 600);
            numericUpDown.Visibility = Visibility.Visible;
        }
        await numericUpDown.RemoteExecute(LoadValue);
        var textBox = await numericUpDown.GetElement<TextBox>("PART_TextBox");

        //Assert
        await Wait.For(async () =>
        {
            await Assert.That(await numericUpDown.GetValue()).IsEqualTo(600);
            await Assert.That(await textBox.GetText()).IsEqualTo("600");
            int viewModelValue = await numericUpDown.RemoteExecute(GetViewModelValue);
            await Assert.That(viewModelValue).IsEqualTo(600);
        });

        static int GetViewModelValue(NumericUpDown numericUpDown)
        {
            return ((BoundNumericUpDownViewModel)numericUpDown.DataContext).Value;
        }
    }

    [Test]
    [Description("Issue 4108")]
    public async Task EnterKey_WithValueAboveMaximum_ShowsCoercedValueAndSelectsAllText()
    {
        var numericUpDown = await LoadXaml<NumericUpDown>("""
        <materialDesign:NumericUpDown Value="1" Maximum="10" />
        """);
        var textBox = await numericUpDown.GetElement<TextBox>("PART_TextBox");

        await textBox.MoveKeyboardFocus();
        await textBox.SetText("99");
        await textBox.SendInput(new KeyboardInput(Key.Enter));

        await Wait.For(async () =>
        {
            await Assert.That(await numericUpDown.GetValue()).IsEqualTo(10);
            await Assert.That(await textBox.GetText()).IsEqualTo("10");
            await Assert.That(await textBox.GetSelectedText()).IsEqualTo("10");
        });
    }

    [Test]
    [Description("Issue 4108")]
    public async Task EnterKey_WithInvalidText_RestoresValueText()
    {
        var numericUpDown = await LoadXaml<NumericUpDown>("""
        <materialDesign:NumericUpDown Value="5" />
        """);
        var textBox = await numericUpDown.GetElement<TextBox>("PART_TextBox");

        await textBox.MoveKeyboardFocus();
        await textBox.SetText("abc");
        await textBox.SendInput(new KeyboardInput(Key.Enter));

        await Wait.For(async () =>
        {
            await Assert.That(await numericUpDown.GetValue()).IsEqualTo(5);
            await Assert.That(await textBox.GetText()).IsEqualTo("5");
            await Assert.That(await textBox.GetSelectedText()).IsEqualTo("5");
        });
    }

    [Test]
    [Description("Issue 4108")]
    public async Task DecimalPlaces_OnIntegerType_IsIgnored()
    {
        var numericUpDown = await LoadXaml<NumericUpDown>("""
        <materialDesign:NumericUpDown DecimalPlaces="2" Value="12" />
        """);
        var textBox = await numericUpDown.GetElement<TextBox>("PART_TextBox");

        await Assert.That(await textBox.GetText()).IsEqualTo("12");
    }

    [Test]
    [Description("Issue 4108")]
    public async Task DecimalPlaces_OnLongUpDown_IsIgnored()
    {
        var longUpDown = await LoadXaml<LongUpDown>("""
        <materialDesign:LongUpDown DecimalPlaces="2" Value="12" />
        """);
        var textBox = await longUpDown.GetElement<TextBox>("PART_TextBox");

        await Assert.That(await textBox.GetText()).IsEqualTo("12");
    }

    [Test]
    [Description("Issue 4108")]
    public async Task DecimalPlaces_OnIntegerType_TypingOverPartOfTextChangesValue()
    {
        var numericUpDown = await LoadXaml<NumericUpDown>("""
        <materialDesign:NumericUpDown DecimalPlaces="2" Value="12" />
        """);
        var textBox = await numericUpDown.GetElement<TextBox>("PART_TextBox");

        // Select only the first two characters (the "12" in "12.00" before the fix) and type over them.
        await textBox.MoveKeyboardFocus();
        await textBox.SendKeyboardInput($"{Key.Home}{ModifierKeys.Shift}{Key.Right}{Key.Right}{ModifierKeys.None}34");

        await Wait.For(async () =>
        {
            await Assert.That(await numericUpDown.GetValue()).IsEqualTo(34);
        });
    }

    [Test]
    [Description("Issue 4108")]
    public async Task SelectAllOnFocusBehavior_WhenTabbingIn_SelectsAllText()
    {
        var stackPanel = await LoadXaml<StackPanel>("""
        <StackPanel>
          <TextBox />
          <materialDesign:NumericUpDown Value="12345">
            <i:Interaction.Behaviors>
              <behaviors:SelectAllOnFocusBehavior />
            </i:Interaction.Behaviors>
          </materialDesign:NumericUpDown>
        </StackPanel>
        """, ("i", typeof(Interaction)), ("behaviors", typeof(SelectAllOnFocusBehavior)));
        var textBox = await stackPanel.GetElement<TextBox>("/TextBox");
        var partTextBox = await stackPanel.GetElement<TextBox>("PART_TextBox");

        await textBox.MoveKeyboardFocus();
        await textBox.SendInput(new KeyboardInput(Key.Tab));

        await Wait.For(async () => { await Assert.That(await partTextBox.GetSelectedText()).IsEqualTo("12345"); });
    }

    [Test]
    [Description("Issue 4108")]
    public async Task SelectAllOnFocusBehavior_WhenClickingIn_SelectsAllText()
    {
        var stackPanel = await LoadXaml<StackPanel>("""
        <StackPanel>
          <TextBox />
          <materialDesign:NumericUpDown Value="12345">
            <i:Interaction.Behaviors>
              <behaviors:SelectAllOnFocusBehavior />
            </i:Interaction.Behaviors>
          </materialDesign:NumericUpDown>
        </StackPanel>
        """, ("i", typeof(Interaction)), ("behaviors", typeof(SelectAllOnFocusBehavior)));
        var textBox = await stackPanel.GetElement<TextBox>("/TextBox");
        var partTextBox = await stackPanel.GetElement<TextBox>("PART_TextBox");

        await textBox.MoveKeyboardFocus();
        await partTextBox.LeftClick(Position.LeftCenter, xOffset: 10);

        await Wait.For(async () => { await Assert.That(await partTextBox.GetSelectedText()).IsEqualTo("12345"); });
    }

    [Test]
    [Description("Issue 4108")]
    public async Task SelectAllOnFocusBehavior_ClickingIncreaseButtonWhileUnfocused_IncreasesValue()
    {
        var stackPanel = await LoadXaml<StackPanel>("""
        <StackPanel>
          <TextBox />
          <materialDesign:NumericUpDown Value="1">
            <i:Interaction.Behaviors>
              <behaviors:SelectAllOnFocusBehavior />
            </i:Interaction.Behaviors>
          </materialDesign:NumericUpDown>
        </StackPanel>
        """, ("i", typeof(Interaction)), ("behaviors", typeof(SelectAllOnFocusBehavior)));
        var textBox = await stackPanel.GetElement<TextBox>("/TextBox");
        var numericUpDown = await stackPanel.GetElement<NumericUpDown>("/NumericUpDown");
        var increaseButton = await numericUpDown.GetElement<RepeatButton>("PART_IncreaseButton");

        await textBox.MoveKeyboardFocus();
        await increaseButton.LeftClick();

        await Wait.For(async () => { await Assert.That(await numericUpDown.GetValue()).IsEqualTo(2); });
    }
}
