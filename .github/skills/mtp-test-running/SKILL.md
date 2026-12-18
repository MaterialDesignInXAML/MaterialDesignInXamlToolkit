---
name: mtp-test-running
description: Run MaterialDesignInXamlToolkit tests correctly with dotnet test, TUnit, and Microsoft Testing Platform. Use when validating changes, choosing a safe test scope, or filtering to the exact affected tests.
---

# Test running with MTP

Use this skill when you need to run or suggest test commands in this repository.

## Repository-specific runner setup

1. Test projects use TUnit and Microsoft.Testing.Platform.
2. `global.json` opts into `test.runner = Microsoft.Testing.Platform` with the .NET 11 SDK.
3. Select projects with `--project` or solutions with `--solution`, not positional paths.
4. Pass runner-specific arguments directly, without an extra `--`.
5. Use `--treenode-filter`, not the VSTest `--filter` option.

## Strong preferences

1. Start with the smallest non-UI test scope that covers the change.
2. Avoid `MaterialDesignThemes.UITests` unless the change is inherently runtime WPF behavior.
3. Only run UI tests after the user explicitly asks or grants permission.
4. When UI tests are necessary, run only the affected tests, never the whole UI suite.

## TUnit filter syntax

TUnit uses `--treenode-filter`.

Format:

`/<Assembly>/<Namespace>/<Class>/<Test>`

- Use `*` as a wildcard within a segment.
- Use `(A)|(B)` inside a segment for OR.
- Prefer exact class and test names over namespace-wide filters.
- Add `--minimum-expected-tests <n>` so an empty selection fails loudly.

## Command patterns

### Example targeted non-UI test run

```powershell
dotnet test --project tests\MaterialDesignThemes.Wpf.Tests\MaterialDesignThemes.Wpf.Tests.csproj -c Release --no-build --treenode-filter "/*/*/AutomationPropertiesNameConverterTests/*" --minimum-expected-tests 1 --no-ansi --no-progress
```

### Example targeted UI validation

```powershell
dotnet test --project tests\MaterialDesignThemes.UITests\MaterialDesignThemes.UITests.csproj -c Release --no-build --treenode-filter "/*/*/DecimalUpDownTests/(NumericButtons_WithMaximum_DisablesPlusButton)|(NumericButtons_WithMinimum_DisablesMinusButton)" --minimum-expected-tests 2 --no-ansi --no-progress
```

### Verify a UI filter before running

```powershell
dotnet test --project tests\MaterialDesignThemes.UITests\MaterialDesignThemes.UITests.csproj -c Release --no-build --list-tests text --no-ansi --treenode-filter "/*/*/DecimalUpDownTests/(NumericButtons_WithMaximum_DisablesPlusButton)|(NumericButtons_WithMinimum_DisablesMinusButton)"
```

## Mistakes to avoid

- Using top-level `dotnet test --filter ...` for these MTP-backed projects.
- Using positional project/solution paths or an extra `--` with the native MTP CLI.
- Omitting the `text` or `json` format before other options after `--list-tests`.
- Running broad UI suites when one or two targeted tests are enough.
- Forgetting `--minimum-expected-tests`, which can hide a bad filter.

## Useful references

- `global.json`
- `tests/MaterialDesignThemes.Wpf.Tests/MaterialDesignThemes.Wpf.Tests.csproj`
- `tests/MaterialDesignThemes.UITests/MaterialDesignThemes.UITests.csproj`
- https://learn.microsoft.com/dotnet/core/testing/unit-testing-with-dotnet-test
- https://tunit.dev/docs/execution/test-filters
