# Testing guidance

For changes that affect what users see, including WPF styles, control templates, layout, and visual states, prefer XAMLTest UI tests in `MaterialDesignThemes.UITests` over unit tests. Verify the affected behavior in the rendered control rather than inspecting the visual tree or asserting style or template details in `MaterialDesignThemes.Wpf.Tests`.

Use unit tests for logic that can be verified without rendering a control.
