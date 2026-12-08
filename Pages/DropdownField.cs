using Microsoft.Maui.Controls.Shapes;

namespace CivicWatch.Pages;

[ContentProperty(nameof(Picker))]
public sealed class DropdownField : Border
{
    public Picker Picker
    {
        set => Content = CreateRow(value);
    }

    public DropdownField()
    {
        Stroke = Theme.Primary;
        StrokeShape = new RoundRectangle { CornerRadius = 12 };
        BackgroundColor = Colors.White;
        MinimumHeightRequest = 52;
    }

    static Grid CreateRow(Picker picker)
    {
        var row = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(40) },
            Padding = new Thickness(12, 0, 0, 0)
        };
        picker.BackgroundColor = Colors.Transparent;
        row.Add(picker);
        var arrow = new Label
        {
            Text = "▾", FontSize = 20, TextColor = Theme.Primary,
            BackgroundColor = Theme.Soft,
            HorizontalTextAlignment = TextAlignment.Center,
            VerticalTextAlignment = TextAlignment.Center
        };
        var open = new TapGestureRecognizer();
        open.Tapped += (_, _) => picker.IsOpen = true;
        arrow.GestureRecognizers.Add(open);
        AutomationProperties.SetIsInAccessibleTree(arrow, false);
        row.Add(arrow, 1);
        return row;
    }
}
