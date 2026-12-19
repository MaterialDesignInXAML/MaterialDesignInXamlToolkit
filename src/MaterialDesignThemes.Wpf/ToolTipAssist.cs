namespace MaterialDesignThemes.Wpf;

public static class ToolTipAssist
{
    public static CustomPopupPlacementCallback MaterialDesign3PlacementCallback => (popup, target, offset) =>
    {
        double x = (target.Width - popup.Width) / 2 + offset.X;
        return new[]
        {
            new CustomPopupPlacement(new Point(x, target.Height + 4 + offset.Y), PopupPrimaryAxis.Horizontal),
            new CustomPopupPlacement(new Point(x, -popup.Height - 4 + offset.Y), PopupPrimaryAxis.Horizontal)
        };
    };

    public static CustomPopupPlacementCallback CustomPopupPlacementCallback => CustomPopupPlacementCallbackImpl;

    public static CustomPopupPlacement[] CustomPopupPlacementCallbackImpl(Size popupSize, Size targetSize, Point offset)
    {
        return new[]
        {
            new CustomPopupPlacement(new Point(targetSize.Width/2 - popupSize.Width/2, targetSize.Height + 14), PopupPrimaryAxis.Horizontal)
        };
    }
}
