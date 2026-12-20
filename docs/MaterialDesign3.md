# Dynamic colors and design tokens

Load `MaterialDesign3.Defaults.xaml` with a `BundledTheme` or `CustomColorTheme`. The default scheme is Tonal Spot with standard contrast. Its seed follows the primary color before swatch contrast adjustment.

## Configure a theme

The following example uses the standard `materialDesign` namespace from the [setup instructions](../README.md).

```xml
<materialDesign:BundledTheme BaseTheme="Light" PrimaryColor="DeepPurple" SecondaryColor="Lime">
  <materialDesign:BundledTheme.MaterialDesign3>
    <materialDesign:MaterialDesign3Options Variant="Expressive"
                                         SeedColor="#A93652"
                                         ContrastLevel="0.5" />
  </materialDesign:BundledTheme.MaterialDesign3>
</materialDesign:BundledTheme>
```

At runtime, get the current theme, change the options and reapply it.

```csharp
var palette = new PaletteHelper();
var theme = palette.GetTheme();
theme.MaterialDesign3 = new MaterialDesign3Options
{
    Variant = MaterialColorUtilities.Variant.Vibrant,
    SeedColor = Colors.Teal,
    Tertiary = Colors.Gold,
    ContrastLevel = 0.5
};
theme.SetBaseTheme(BaseTheme.Dark);
palette.SetTheme(theme);
```

* Choose Monochrome, Neutral, TonalSpot, Vibrant, Expressive, Fidelity, Content, Rainbow or FruitSalad.
* Contrast ranges from −1 to 1. Zero is standard. Reduced contrast can make text harder to read.
* `Primary`, `Secondary` and `Tertiary` supply optional palette source colors. MaterialColorUtilities derives role colors and foregrounds for each brightness. The separate MD2 swatch properties keep their original meaning.
* Set `SeedColor` to null to follow the primary swatch. Set `theme.MaterialDesign3` to null and reapply the theme to reset all options.

In the MD3 demo, open **Home → Customize colors**. Choose **Apply to demo** and use the app bar to switch brightness. **Reset colors** restores the default generation settings for the current theme.

## Reuse tokens

The **Design tokens** page lists the keys in `MaterialDesign3.Tokens.xaml`. The component dictionaries resolve geometry and typography at load time so individual styles work outside an application-wide defaults dictionary. Use dynamic resources for colors that must update when the theme changes.

```xml
<Border Background="{DynamicResource MaterialDesign3.Brush.SurfaceContainer}"
        CornerRadius="{StaticResource MaterialDesign3.Shape.Medium}"
        Padding="{StaticResource MaterialDesign3.Spacing.Card}">
  <TextBlock Foreground="{DynamicResource MaterialDesign3.Brush.OnSurface}"
             Style="{StaticResource MaterialDesignTitleMediumTextBlock}"
             Text="Account settings" />
</Border>
```

## Validate text fields

The MD3 field templates display the first WPF validation message below the editor. It replaces helper text and wraps to the available width. Leave the field height automatic and use an auto-sized grid row so the message can grow with the text. Use `MinHeight` to set the minimum editor height.

Open **Validation errors** from the navigation menu or **Fields** to compare validation across text, password, selection, suggestion, date, time and numeric inputs. **Fill examples** supplies valid values and **Reset errors** restores the invalid samples.

The **Fields** demo shows filled and outlined examples. Enter a value to restore helper text or clear it to see the error. Enable **Show email errors in a popup on focus** to try `ValidationAssist.UsePopup` with `ValidationAssist.OnlyShowOnFocus`. This mode requires an adorner layer. Use `ValidationAssist.Suppress` to hide the message while keeping the error state.

The validation message is available through UI Automation help text. On .NET 8 and later, inline messages also raise polite live region notifications.

## Review visual changes

Run the WPF suite on Windows with `dotnet run --project tests/MaterialDesignThemes.Wpf.Tests -f net10.0-windows`. The suite compares 96 DPI light and dark renders with the PNGs in `tests/MaterialDesignThemes.Wpf.Tests/VisualBaselines`. The top row shows a filled, disabled, focus-ring and outlined button. The lower row shows checked selection controls and both switch states. The focus ring is shown explicitly to avoid taking keyboard focus from the desktop.

On a mismatch, inspect the actual image in the test output's `TestResults` directory. For an intentional change, set `MD3_RECORD_BASELINES` to a separate output directory for one run, then clear it. Review the new images before replacing the checked-in references and rerun the suite in comparison mode.

### Check the demo at multiple display scales

On a Windows desktop, run the following commands from the repository root. Record a reference from a known good build and review the PNGs. Run verification against that same directory after making changes.

```powershell
$baseline = Join-Path $env:TEMP "MD3-reference"
dotnet run --project tests/MaterialDesign3.Demo.VisualTests -- record $baseline
dotnet run --project tests/MaterialDesign3.Demo.VisualTests -- verify $baseline
```

The runner opens a hidden WPF window, sends it per-monitor DPI changes and checks that WPF accepted each scale. It checks the navigation layout and app bar controls at widths of 540, 1100 and 1280 DIP. It captures the initial 1100 × 800 DIP viewport of each page in both themes at 100%, 125%, 150%, 175% and 200%. To check a single scale against the full reference set, append its percentage to the verification command, for example `verify $baseline 125`.

Recording requires an empty or new directory. Keep the same Windows settings, fonts, locale and demo data between runs. Verification exits with an error for missing, extra or changed images and writes mismatched renders under `actual`. A pixel counts as changed if the sum of the absolute channel differences exceeds 36. An image fails when more than 0.5% of pixels change. Use the smaller control baselines above for details that occupy little of a page.

The captures use reduced motion and exclude pointer hover. To check interaction in the demo, open the app bar settings and toggle **Reduce motion**. Windows animation settings take precedence. The **Accessibility** page has local touch target and motion examples. Use Tab and the arrow keys to check navigation and Space to toggle a selection. The switch, ripple, progress and navigation tests also check their reduced-motion behavior.
