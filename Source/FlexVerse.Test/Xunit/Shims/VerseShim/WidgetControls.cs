using System;
using System.Collections.Generic;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;

namespace RimWorld.Planet
{
    public class WorldObject { }
}

namespace RimWorld
{
    public class Faction { }

    public enum QualityCategory : byte
    {
        Awful,
        Poor,
        Normal,
        Good,
        Excellent,
        Masterwork,
        Legendary,
    }

    public record struct QualityRange
    {
        public QualityCategory min;
        public QualityCategory max;

        public QualityRange(QualityCategory min, QualityCategory max) =>
            (this.min, this.max) = (min, max);

        public static QualityRange All => new(QualityCategory.Awful, QualityCategory.Legendary);
    }
}

namespace Verse
{
    public enum MultiCheckboxState : byte
    {
        On,
        Off,
        Partial,
    }

    public enum ToStringStyle : byte
    {
        Integer,
        FloatOne,
        FloatTwo,
    }

    public record struct IntRange
    {
        public int min;
        public int max;

        public IntRange(int min, int max)
        {
            this.min = min;
            this.max = max;
        }
    }

    public struct Rot4 { }

    public struct RectAggregator
    {
        public RectAggregator(Rect parent, int contextHash, Vector2? margin) { }
    }

    public struct TaggedString
    {
        public static implicit operator string(TaggedString value) => string.Empty;

        public static implicit operator TaggedString(string value) => default;
    }

    public class Def
    {
        public virtual TaggedString LabelCap => default;
    }

    public class ThingDef : Def { }

    public class ThingStyleDef : Def { }

    public class Thing
    {
        public virtual string LabelCap => string.Empty;
    }

    public class Hediff { }

    public class SoundDef : Def { }

    public class Dialog_InfoCard
    {
        public struct Hyperlink
        {
            public Thing thing;
            public Def def;
            public string Label => null;
        }
    }

    // Inert substitutes for native calls. These do not emulate Unity input.
    public static partial class Widgets
    {
        public static int MaxFillableBarChangeRate = 3;

        public enum DraggableResult
        {
            Idle,
            Pressed,
            Dragged,
            DraggedThenPressed,
        }

        public enum ColorComponents
        {
            All = 63,
        }

        public struct DropdownMenuElement<Payload> { }

        public static void HyperlinkWithIcon(
            Rect rect,
            Dialog_InfoCard.Hyperlink link,
            string text,
            float iconMargin,
            float textOffsetX,
            Color? color,
            bool truncateLabel,
            string suffix
        ) { }

        public static bool ButtonImageFitted(
            Rect rect,
            Texture2D texture,
            Color color,
            Color hover
        ) => false;

        public static bool ButtonImageWithBG(Rect rect, Texture2D image, Vector2? size) => false;

        public static void DrawLine(Vector2 start, Vector2 end, Color color, float width) { }

        public static void DrawMenuSection(Rect rect) { }

        public static void DrawWindowBackground(Rect rect) { }

        public static void DrawWindowBackgroundTutor(Rect rect) { }

        public static void DrawTitleBG(Rect rect) { }

        public static void DrawOptionBackground(Rect rect, bool selected) { }

        public static void DrawButtonGraphic(Rect rect) { }

        public static void DrawShadowAround(Rect rect) { }

        public static void DrawHighlightIfMouseover(Rect rect) { }

        public static void DrawHighlight(Rect rect) { }

        public static void DrawLightHighlight(Rect rect) { }

        public static void DrawStrongHighlight(Rect rect, Color? color) { }

        public static void DrawHighlightSelected(Rect rect) { }

        public static void DrawTextHighlight(Rect rect, float expandBy, Color? color) { }

        public static void DrawAltRect(Rect rect) { }

        public static void DrawAtlas(Rect rect, Texture2D atlas, bool drawTop) { }

        public static void DrawAtlasWithMaterial(
            Rect rect,
            Texture2D atlas,
            Material mat,
            bool drawTop
        ) { }

        public static void DrawTexturePart(Rect rect, Rect uv, Texture2D texture) { }

        public static void DrawStringOnMap(Vector2 position, string str, Color color) { }

        public static void MouseAttachedLabel(string label, float x, float y, Color? color) { }

        public static void WorldAttachedLabel(
            Vector3 position,
            string label,
            float x,
            float y,
            Color? color
        ) { }

        public static void LabelScrollable(
            Rect rect,
            string label,
            ref Vector2 scroll,
            bool pass,
            bool reserve,
            bool longLabel
        ) { }

        public static void BeginGroup(Rect rect) { }

        public static void CheckboxLabeled(
            Rect rect,
            string label,
            ref bool checkOn,
            bool disabled,
            Texture2D texChecked,
            Texture2D texUnchecked,
            bool placeCheckboxNearText,
            bool paintable
        ) { }

        public static bool CheckboxLabeledSelectable(
            Rect rect,
            string label,
            ref bool selected,
            ref bool checkOn,
            Texture2D labelIcon,
            float labelIconScale
        ) => default;

        public static MultiCheckboxState CheckboxMulti(
            Rect rect,
            MultiCheckboxState state,
            bool paintable
        ) => state;

        public static bool ColorBox(
            Rect rect,
            ref Color color,
            Color boxColor,
            int colorSize,
            int colorPadding,
            Action<Color, Rect> extraOnGUI
        ) => default;

        public static void ColorSelectorIcon(
            Rect rect,
            Texture icon,
            Color color,
            bool drawColor
        ) { }

        public static void ColorTemperatureBar(
            Rect rect,
            ref Color color,
            ref bool dragging,
            float? colorValueOverride
        ) { }

        public static void DraggableBar(
            Rect barRect,
            Texture2D barTexture,
            Texture2D barHighlightTexture,
            Texture2D emptyBarTex,
            Texture2D dragBarTex,
            ref bool draggingBar,
            float barValue,
            ref float targetValue,
            IEnumerable<float> bandPercentages,
            int increments,
            float min,
            float max
        ) { }

        public static void EndGroup() { }

        public static Rect FillableBar(Rect rect, float fillPercent) => rect;

        public static void FillableBarChangeArrows(Rect barRect, int changeRate) { }

        public static void FloatRange(
            Rect rect,
            int id,
            ref FloatRange range,
            float min,
            float max,
            string labelKey,
            ToStringStyle valueStyle,
            float gap,
            GameFont sliderLabelFont,
            Color? sliderLabelColor,
            float roundTo
        ) { }

        public static float FrequencyHorizontalSlider(
            Rect rect,
            float freq,
            float minFreq,
            float maxFreq,
            bool roundToInt
        ) => freq;

        public static void HSVColorWheel(
            Rect rect,
            ref Color color,
            ref bool currentlyDragging,
            float? colorValueOverride,
            string controlName
        ) { }

        public static void IntRange(
            Rect rect,
            int id,
            ref IntRange range,
            int min,
            int max,
            string labelKey,
            int minWidth
        ) { }

        public static void QualityRange(Rect rect, int id, ref QualityRange range) { }

        public static bool RadioButton(Vector2 topLeft, bool chosen, bool disabled) => default;

        public static bool RadioButtonLabeled(
            Rect rect,
            string labelText,
            bool chosen,
            bool disabled
        ) => default;

        public static bool ColorTextfields(
            ref RectAggregator aggregator,
            ref Color color,
            ref string[] buffers,
            ref Color colorBuffer,
            string previousFocusedControlName,
            string controlName,
            ColorComponents editable,
            ColorComponents visible
        ) => default;

        public static bool ButtonImage(
            Rect butRect,
            Texture2D tex,
            Color baseColor,
            Color mouseoverColor,
            bool doMouseoverSound,
            string tooltip
        ) => default;

        public static DraggableResult ButtonImageDraggable(
            Rect butRect,
            Texture2D tex,
            Color baseColor,
            Color mouseoverColor
        ) => default;

        public static DraggableResult ButtonInvisibleDraggable(
            Rect butRect,
            bool doMouseoverSound
        ) => default;

        public static DraggableResult ButtonTextDraggable(
            Rect rect,
            string label,
            bool drawBackground,
            bool doMouseoverSound,
            bool active,
            TextAnchor? overrideTextAnchor
        ) => default;

        public static bool ButtonTextSubtle(
            Rect rect,
            string label,
            float barPercent,
            float textLeftMargin,
            SoundDef mouseoverSound,
            Vector2 functionalSizeOffset,
            Color? labelColor,
            bool highlight
        ) => default;

        public static void DrawTextureFitted(
            Rect outerRect,
            Texture tex,
            float scale,
            float alpha
        ) { }

        public static void FloatRangeWithTypeIn(
            Rect rect,
            int id,
            ref FloatRange fRange,
            float sliderMin,
            float sliderMax,
            ToStringStyle valueStyle,
            string labelKey
        ) { }

        public static void Dropdown<Target, Payload>(
            Rect rect,
            Target target,
            Color iconColor,
            Func<Target, Payload> getPayload,
            Func<Target, IEnumerable<DropdownMenuElement<Payload>>> menuGenerator,
            string buttonLabel,
            Texture2D buttonIcon,
            string dragLabel,
            Texture2D dragIcon,
            Action dropdownOpened,
            bool paintable,
            float? contractButtonIcon
        ) { }

        public static string DelayedTextField(
            Rect rect,
            string text,
            ref string buffer,
            string previousFocusedControlName,
            string controlName
        ) => text;

        public static void IntEntry(
            Rect rect,
            ref int value,
            ref string editBuffer,
            int multiplier
        ) { }

        public static string TextArea(Rect rect, string text, bool readOnly) => text;

        public static void TextFieldNumeric<T>(
            Rect rect,
            ref T val,
            ref string buffer,
            float min,
            float max
        )
            where T : struct { }

        public static void TextFieldPercent(
            Rect rect,
            ref float val,
            ref string buffer,
            float min,
            float max
        ) { }

        public static void TextFieldVector(
            Rect rect,
            ref Vector3 vector,
            ref string[] buffer,
            float min,
            float max
        ) { }

        public static void DefIcon(
            Rect rect,
            Def def,
            ThingDef stuffDef,
            float scale,
            ThingStyleDef thingStyleDef,
            bool drawPlaceholder,
            Color? color,
            Material material,
            int? graphicIndexOverride,
            float alpha
        ) { }

        public static void DefLabelWithIcon(
            Rect rect,
            Def def,
            float iconMargin,
            float textOffsetX
        ) { }

        public static bool InfoCardButton(float x, float y, ThingDef thingDef, ThingDef stuffDef) =>
            default;

        public static bool InfoCardButton(Rect rect, Def def) => default;

        public static bool InfoCardButton(Rect rect, Hediff hediff) => default;

        public static bool InfoCardButton(float x, float y, WorldObject worldObject) => default;

        public static bool InfoCardButtonCentered(Rect rect, Thing thing) => default;

        public static bool InfoCardButtonCentered(Rect rect, Faction faction) => default;

        public static bool LabelFit(Rect rect, string label) => default;

        public static void LabelWithIcon(
            Rect rect,
            string label,
            Texture2D labelIcon,
            float labelIconScale
        ) { }

        public static void ListSeparator(ref float curY, float width, string label) { }

        public static void LongLabel(
            float x,
            float width,
            string label,
            ref float curY,
            bool draw
        ) { }

        public static void NoneLabel(ref float curY, float width, string customLabel) { }

        public static void ThingIcon(
            Rect rect,
            Thing thing,
            float alpha,
            Rot4? rot,
            bool stackOfOne,
            float scale,
            bool grayscale
        ) { }

        public static void ThingIcon(
            Rect rect,
            ThingDef thingDef,
            ThingDef stuffDef,
            ThingStyleDef thingStyleDef,
            float scale,
            Color? color,
            int? graphicIndexOverride,
            float alpha
        ) { }
    }
}
