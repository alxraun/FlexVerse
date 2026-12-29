#load "../lib/assert.csx"
using FlexVerse;

class RowWindow : Window
{
    public int Checks, Selections, DisabledClicks, PaintA, PaintB;
    public override Vector2 InitialSize => new(360, 220);

    public override void DoWindowContents(Rect rect)
    {
        FVUI.Render("row-input", rect, new View
        {
            FlexDirection = FlexDirections.Column,
            Children = new WidgetList
            {
                new CheckboxRow
                {
                    Height = 36.Point(),
                    Label = "Click this label",
                    Checked = Checks > 0,
                    OnValueChange = (Action<bool>)(value => Checks += value ? 1 : -1),
                },
                new RadioRow
                {
                    Height = 36.Point(),
                    Label = "Select",
                    Checked = Selections > 0,
                    OnValueChange = (Action<bool>)(_ => Selections++),
                },
                new RadioRow
                {
                    Height = 36.Point(),
                    Label = "Disabled",
                    Disabled = true,
                    OnValueChange = (Action<bool>)(_ => DisabledClicks++),
                },
                new CheckboxRow
                {
                    Height = 36.Point(), Label = "Drag from here", Paintable = true, Checked = PaintA > 0,
                    OnValueChange = (Action<bool>)(v => PaintA += v ? 1 : -1),
                },
                new CheckboxRow
                {
                    Height = 36.Point(), Label = "Drag to here", Paintable = true, Checked = PaintB > 0,
                    OnValueChange = (Action<bool>)(v => PaintB += v ? 1 : -1),
                },
            },
        });
    }

    public Task Paint()
    {
        int x = (int)((windowRect.x + Margin + 35) * Prefs.UIScale);
        int y = (int)((windowRect.y + Margin + 126) * Prefs.UIScale);
        return Rwh.Mouse.Drag(x, y, x, y + (int)(36 * Prefs.UIScale));
    }

    public Task ClickRow(int index) => Rwh.Mouse.Click(
        (int)((windowRect.x + Margin + 35) * Prefs.UIScale),
        (int)((windowRect.y + Margin + 18 + index * 36) * Prefs.UIScale));
}

Find.WindowStack.TryRemoveAssignableFromType(typeof(Dialog_MessageBox), doCloseSound: false);
var window = new RowWindow();
Find.WindowStack.Add(window);
try
{
    await Rwh.WaitFrames(4);
    await window.ClickRow(0);
    Assert.Equal(1, window.Checks);
    await window.ClickRow(1);
    Assert.Equal(1, window.Selections);
    await window.ClickRow(2);
    Assert.Equal(0, window.DisabledClicks);
    await window.ClickRow(0);
    Assert.Equal(0, window.Checks);
    await window.Paint();
    Assert.Equal(1, window.PaintA);
    Assert.Equal(1, window.PaintB);
}
finally
{
    Find.WindowStack.TryRemove(window, doCloseSound: false);
    FVUI.Release("row-input");
}
