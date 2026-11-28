using TerminaCore.DOMCore.Enums;
using TerminaCore.DOMCore.Style;
using TerminaCore.Graphics;

public static class ModelNodeStyles
{
    public static void ButtonLabelsStyling(StyleConfiguration style)
    {
        style.Display = Display.Flex;
        style.FlexPath = FlexPath.FlexRow;
        style.JustifyContent = FlexPosition.SpaceBetween;
    }
}