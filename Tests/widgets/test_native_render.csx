#load "../fixtures/probe_window.csx"
using FlexVerse;
using FlexVerse.Test.Explorer.Tests;

await ProbeWindow.Run(rect =>
{
    Widget[] samples =
    {
        new NativeSettings(),
        new ThingIcon { ThingDef = ThingDefOf.Steel },
        new DefIcon { Def = ThingDefOf.Steel },
        new InfoCardButton { Def = ThingDefOf.Steel },
        new HyperlinkWithIcon { Hyperlink = new Dialog_InfoCard.Hyperlink(ThingDefOf.Steel) },
        new LabelFit { Content = "Label" },
        new Label
        {
            Content = "Label",
            Width = 80.Point(),
            TextWrap = false,
            TextOverflow = TextOverflowMode.Ellipsis,
        },
        new LongLabel { Content = "Description" },
        new ListSeparator { Content = "Options" },
        new NoneLabel(),
        new BackButton(),
        new CloseButton(),
        new ImageButton { Texture = TexButton.Info, Mode = ImageButtonMode.Fitted },
        new SubtleButton { Label = "Subtle" },
        new DraggableButton { Label = "Drag" },
        new PercentField { Label = "Volume" },
        new DefLabelWithIcon { Def = ThingDefOf.Steel },
        new FillableBar { Value = 0.5f },
        new MultiCheckbox(),
        new SelectableCheckboxRow { Label = "Select" },
        new Dropdown<int> { Value = 1, Options = new[] { new DropdownOption<int>("One", 1) } },
        new IntRangeSlider(),
        new FloatRangeSlider { AllowTyping = true },
        new QualityRangeSlider(),
        new FrequencySlider(),
        new DraggableBar(),
        new ColorSelector { Colors = new[] { Color.white, Color.black } },
        new ColorTextfields(),
        new HSVColorWheel(),
        new ColorTemperatureBar(),
        new View
        {
            FlexDirection = FlexDirections.Row,
            Children = new WidgetList
            {
                new Label { Content = "Name", TextAlign = TextAnchor.MiddleRight },
                new TextField { Value = "" },
            },
        },
        new NumericField { Label = "Weight" },
        new DelayedTextField { Label = "Delay" },
        new TextArea { Label = "Notes" },
        new IntEntry { Label = "Count" },
        new VectorField { Label = "Offset" },
        new ScrollableLabel { Content = "Description" },
        new Highlight
        {
            Children = new WidgetList
            {
                new Label
                {
                    Content = "Cancel".Translate().ToString(),
                    TextAlign = TextAnchor.UpperLeft,
                },
            },
        },
    };
    foreach (var sample in samples)
    {
        try
        {
            FVUI.Render("native-sample", rect, sample);
            // The renderer logs native exceptions. Also exercise the mounted hook directly so they fail this test.
            var root = FVUI.GetEngine("native-sample").GetRoot();
            Assert.NotNull(root);
            root.OnGUI(rect);
        }
        catch (Exception e)
        {
            throw new Exception(sample.GetType().Name, e);
        }
        finally
        {
            FVUI.Release("native-sample");
        }
    }
});
