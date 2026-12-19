# RFC — Material Design 3 integration for WPF

[Draft #4149](https://github.com/MaterialDesignInXAML/MaterialDesignInXamlToolkit/pull/4149) is a working reference for design review. **Please do not merge the prototype as a unit.** The immediate request is feedback on package boundaries, the theming API and resource keys. Individual changes can then be reviewed against `master`.

The original API and key inventories compare upstream `8f56f89b` with prototype `ec016453`. The runtime checks below cover `158049db`. The [demo and theme guide](MaterialDesign3.md) describes what runs today. The proposals below have not been approved.

## Decisions for maintainers

| Decision | Current implementation | Proposed direction |
| --- | --- | --- |
| Should an MD2 application have to restore the color utility? | All consumers of MaterialDesignThemes get it. | Prefer an optional MD3 package if keeping the MD2 dependency graph stable is a requirement. Decide this before merging the theme API. |
| Who owns scheme configuration? | Theme objects expose a mutable options object and three MaterialColorUtilities enum types. | Start with the smallest accepted seed, mode and contrast contract. Keep engine-specific types in the optional package if it is split out. |
| How should MD3 be selected? | Defaults select styles. A theme created before its defaults can now generate roles on first lookup. | Require an explicit MD3 provider or theme entry point for generation. Preserve local dictionaries, runtime theme changes and dialog overrides. |
| Which names are supported? | New files use `MaterialDesign3.*.xaml`. Keys include both versioned and shared names. | Use `MaterialDesign3.` for new MD3-only keys. Retain existing consumer keys as aliases where approved. Agree on implicit styles and alias policy before adding controls. |
| Which types belong in the public API? | Seven additional exported types, including four in namespaces named Internal. | Keep implementation helpers internal wherever WPF permits. Request separate approval for a control, attached property or template part that applications would depend on. |

## Packaging and MD2 impact

The prototype adds a project reference from [MaterialDesignThemes.Wpf](../src/MaterialDesignThemes.Wpf/MaterialDesignThemes.Wpf.csproj) to the repository's MaterialColorUtilities project. The NuGet package ID is **MaterialDesignColorUtilities**. Inspection of the locally packed MaterialDesignThemes test version `5.9.123` found a dependency on `MaterialDesignColorUtilities 3.4.123` in each dependency group, including .NET Framework 4.6.2, .NET 8 Windows and .NET 10 Windows. These are local test versions. Nothing was published.

- **Restore and deployment.** MD2 applications would receive an additional package and assembly. Existing private feeds and offline deployment pipelines would need to include it. Choosing MD2 XAML does not change NuGet restore.
- **Runtime.** [ApplyScheme](../src/MaterialDesignThemes.Wpf/ResourceDictionaryExtensions.cs) generates colors for explicit MD3 options, recognized MD3 defaults or a previously activated palette. Otherwise a deferred dictionary registers keys so a later MD3 lookup can generate the current scheme. A key being present does not imply that its value has been generated. Looking up a deferred role, including through enumeration of values, can activate the generator.
- **Switching themes.** [PaletteHelper](../src/MaterialDesignThemes.Wpf/PaletteHelper.cs) batches built-in palette updates. [#4151](https://github.com/MaterialDesignInXAML/MaterialDesignInXamlToolkit/pull/4151) isolates the change against upstream without MD3 dependencies. Use the upstream implementation if it lands.
- **Public contract.** `MaterialDesign3Options` exposes `Variant`, `SpecVersion` and `Platform` from the utility assembly. Hiding the dependency with `PrivateAssets` would leave public type references and executable code requiring the assembly.
- **Build and release.** [BuildNugets.ps1](../build/BuildNugets.ps1) and [UpdateNugets.ps1](../build/UpdateNugets.ps1) change the package workflow. The prototype assigns versions per project and packs the utility alongside the existing packages. Review release ordering and dependency versions independently of control styling.

**Option A — one package** Accept the dependency, document it, and gate scheme generation behind explicit MD3 activation. This keeps the current resource assembly and setup simpler. It still changes every consumer's restore graph.

**Option B — optional MD3 integration** Keep toolkit-owned theme contracts in core, put the generator and utility-facing configuration in a companion package, and register it explicitly for MD3. Decide whether dictionaries remain in core or move with the integration. Moving them would change pack URIs and require a compatibility plan. Test designer loading and resource lookup across assemblies before choosing this route.

**First decision requested** — Should a plain MD2 restore keep its existing dependency graph? If yes, I recommend B. If the extra dependency is acceptable, A avoids introducing a second installation step.

### Option B feasibility check

A local experiment packaged a small adapter against unmodified upstream `MaterialDesignThemes` and the repository’s `MaterialDesignColorUtilities`. A consumer referenced only the adapter. Its local resource dictionary took an initialized theme dictionary, generated Primary and OnPrimary, subscribed to the existing theme manager and unsubscribed on disposal. It required no new core API.

- On .NET Framework 4.6.2, .NET 8 and .NET 10, a button followed light, dark and seed changes. The roles stayed local and stopped updating after disposal. The existing MD2 defaults pack URI resolved. The upstream MD2-only consumer omitted the utility assembly.
- For a first implementation, keep existing dictionaries and pack URIs in core. Put generator options, enum references and generation in the companion. Require explicit registration per MD3 scope. Document what an application should do if it loads MD3 styles without a provider. Move the prototype’s generator-facing members out of core before shipping this model.
- The experiment used two roles and code-based registration. It did not validate a full MD3 dictionary set, XAML designer loading, scoped dialogs, subscription lifetime across resource replacement or notification ordering for other theme listeners. Those remain acceptance checks.
- Publish the utility and compatible core before the companion. Validate version constraints in the pack and dependency-update scripts, then test both install paths using isolated offline feeds. No package has been published.

### Prototype measurements

Local Windows checks at `158049db` compared a .NET 10 Release MD2 app with upstream `8f56f89b`. Median time per switch fell from 6.03 ms to 0.93 ms. Calling-thread allocations fell from 1,824,819 to 64,231 bytes. Median initialization was about 552 ms for both. The test used an offscreen window with four controls, ten warm-up switches and 100 timed switches per process, alternating build order over ten measured pairs. It measured synchronous layout and excluded rendering completion. Results are specific to that window.

Across all three targets, the MD2-only probe switched themes without loading the utility assembly or realizing the palette. Both mixed-theme directions passed using local packages. These runtime results leave the integrated package dependency unchanged.

## Public API inventory

Compared declared public and protected members of exported types in the .NET 10 Windows builds of `MaterialDesignThemes.Wpf.dll` with reflection. The comparison found additions on 18 types, seven of them new, and no removed signatures. The table groups dependency property identifiers with their accessors. It covers the toolkit assembly, not demo code or the utility's pre-existing API. Reflection does not establish behavioral, XAML or binary compatibility across all targets.

| Type under `MaterialDesignThemes.Wpf` | Added surface | Review proposal |
| --- | --- | --- |
| **MaterialDesign3Options** (new) | Default constructor, nullable Color properties SeedColor, Primary, Secondary and Tertiary, Variant, SpecVersion, Platform, double ContrastLevel | Decide ownership and enum exposure first. |
| BundledTheme, CustomColorTheme, Theme | Each adds a read/write MaterialDesign3 options property | Keep one consistent opt-in and document when changes take effect. |
| **TopAppBar** (new) | HeaderedContentControl, default constructor, Title, ExpandedHeight and ScrollOffset dependency properties, OnApplyTemplate override | Review a dedicated control against a style or attached behavior in the navigation PR. |
| **ChipAssist** (new) | IsAvatar and IsSelected attached properties | Review selection ownership and overlap with ListBoxItem. |
| ButtonAssist | UseTouchTarget attached property | Decide whether a style can own the layout. |
| CheckBoxAssist | CheckMarkBrush attached property | Prefer a theme role unless callers need an override. |
| ComboBoxAssist | DropDownTemplate attached property | Review template customization and fallback behavior. |
| DialogHost | DialogCardStyle dependency property | Review alongside dialog theming and resource scope. |
| Snackbar | HasCloseButton dependency property and CloseButtonPartName constant | Review template part, dismissal and queue behavior together. |
| TabAssist | HeaderIcon attached property | Compare with using a header template. |
| ToolTipAssist | Read-only MaterialDesign3PlacementCallback | Consider keeping placement in the template implementation. |
| **Behaviors.Internal.KeyboardFocusAssist** (new) | Track and read-only IsVisible attached properties | Check whether XAML can consume an internal helper. |
| **Converters.Internal.GridSplitterDirectionConverter** (new) | Constructor, Instance, Convert and ConvertBack | Keep converter implementation private to the dictionary if possible. |
| Internal.InternalTextFieldAssist | IsMaterialDesign3 and ShowFieldError attached properties | Avoid adding public template switches. |
| **Internal.ScopedTheme** (new) | Brushes attached property | Keep resource propagation internal. |
| **Internal.TextFieldStyleExtension** (new) | Constructor taking two string keys and ProvideValue | Check compiled XAML and designer requirements before narrowing visibility. |

## Naming and shared template audit

Of 53 changed MD3 theme dictionaries, 45 are additions and eight modify existing files. All 45 new filenames follow the roadmap's `MaterialDesign3.<Control>.xaml` convention. A text scan of the 53 files found 174 distinct literal `x:Key` values beginning with `MaterialDesign3.` and 380 beginning with `MaterialDesign` but lacking that prefix. These include local resources and legacy names. The count alone cannot establish how many are new public styles or naming defects.

For example, `MaterialDesign3.NavigationRailListBox` and `MaterialDesign3.SmallTopAppBar` are versioned. `MaterialDesignFilledButton` and `MaterialDesignAssistChip` are not. For each extraction, compare keys with both upstream defaults dictionaries. Preserve existing lookup paths, test implicit and explicit style resolution, and avoid silently renaming keys that applications already use.

The MD2 defaults now use the local foreground for implicit TextBox, RichTextBox, PasswordBox, ComboBox, CheckBox and RadioButton styles inside an MD3 window. Local control values still take precedence. Standalone MD2 windows retain inherited foregrounds. Explicit keyed styles are outside this change. The following shared paths still warrant MD2 regression testing.

| Shared area | Change and compatibility checks |
| --- | --- |
| TextBox, PasswordBox, ComboBox, AutoSuggestBox, SmartHint | FieldOutline replaces the outer Border in shared templates. MD3 requests a cutout. Check MD2 floating labels, explicit hint brushes, focus transitions, custom styles and template-part lookup. |
| DatePicker, TimePicker, NumericUpDown | Nested field validation and layout. Check helper text, disabled states, counters, editor focus and error recovery. |
| ValidationErrorTemplate | Additional MD3 validation resources. Exercise existing adorner, popup, suppression and focus options with and without an adorner layer. |
| DialogHost | Shared template and code now handle dialog card styles and scoped colors. Verify inherited and explicit light and dark modes, including embedded dialogs. |
| ComboBoxPopup, RatingBar, Snackbar, SnackbarMessage and SnackbarMessageQueue | Check template replacement, the original five-input rating converter path, action dismissal, timeout and queued messages. |
| PasswordBoxRevealTextBoxBehavior | Visibility events during teardown can move focus. The independent fix is [#4150](https://github.com/MaterialDesignInXAML/MaterialDesignInXamlToolkit/pull/4150). Take the upstream version after it lands. |

## Coverage against [roadmap #2475](https://github.com/MaterialDesignInXAML/MaterialDesignInXamlToolkit/issues/2475)

Coverage denotes working prototype examples, not a request to close roadmap tasks.

| Roadmap area | Evidence in the prototype | Outstanding decision or gap |
| --- | --- | --- |
| Defaults and color | Existing MD3 defaults integrate the dictionaries. Dynamic Color Tool and Design tokens show seed-based palettes, containers, surface roles and optional tertiary override. | Resolve dependencies, tertiary API and generation cost. |
| Typography | TextBlock styles, type scale and responsive Typography page | Roboto and Noto font extensions, font distribution and deprecation policy remain open. |
| Buttons | Filled, tonal, outlined, text, elevated, icon, floating and extended actions on Buttons | Agree on key aliases and legacy mappings. |
| Cards | Elevated, filled and outlined cards, including validation examples | Check custom surfaces and nested theme changes. |
| Chips | Assist, filter, input and suggestion examples | Decide selection and avatar API. |
| Dialogs | Confirmation, embedded forms, dialog modes and validation | Review scope and custom template contracts. |
| Navigation bar, drawer and rail | Dedicated dictionaries, demo pages and adaptive shell | Verify keyboard use, RTL and sizing at shell breakpoints. |
| Top app bars | Small, center-aligned, medium and large styles, scroll offset and collapse | Decide control versus behavior. |

## Proposed extraction and migration order

Each numbered area is a review boundary. Split further if a change can be tested and merged on its own. Start from current upstream after prerequisites land, bring the relevant demo samples and tests with each feature, and leave unrelated files on the reference branch.

| Order | Independently reviewable work | Prerequisite |
| --- | --- | --- |
| 1 | PasswordBox teardown and focus regression | [#4150](https://github.com/MaterialDesignInXAML/MaterialDesignInXamlToolkit/pull/4150), based on upstream |
| 2 | Color roles, package metadata, theme activation and minimal API | Maintainer decision on packaging and API |
| 3 | Tokens, typography, elevation and motion | 2 |
| 4 | Buttons, FABs, icons, split buttons and legacy mappings | 3 |
| 5 | Selection controls, chips and tabs | 3 |
| 6 | Text fields, floating labels, validation and nested editor contract | 3 |
| 7 | Date, time, numeric and color pickers | 6 for nested editors |
| 8 | Progress indicators and sliders | 3, coordinate button integration with 4 |
| 9 | Cards, dialogs, snackbars and tooltips | 3, coordinate input examples with 6 |
| 10 | Menus, dropdowns and popups | 3 and the shared combo contract in 6 |
| 11 | Navigation, lists and app bars | 3 |
| 12 | Desktop controls, grids, trees, scrolling and toolbars | Relevant foundations and editors |
| 13 | Demo shell, navigation, presentation and visual runner | Accepted feature PRs |

**Migration checks for each extraction**

1. Build the affected targets. Compare the public surface and installed NuGet dependencies with upstream. Restore a minimal MD2 consumer from local packages, including offline restore where supported.
2. Run the existing WPF tests and add a failing regression case for behavior changes. Compare MD2 implicit and explicit styles with upstream. Verify MD3 in light and dark, at multiple DPIs, with keyboard navigation and reduced motion.
3. Record any changed keys, pack URIs or defaults and provide a migration example before requesting review. Preserve the existing MD2 setup for applications that do not opt in.
4. Keep missing controls in separate follow-up work. Retire the reference PR when the agreed pieces have landed or been superseded.
