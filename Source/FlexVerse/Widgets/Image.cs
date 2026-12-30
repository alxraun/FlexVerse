// parents: @.frostline/graph/m-image-widget.xml

using FlexVerse.Yoga;
using UnityEngine;
using Verse;

namespace FlexVerse
{
    public enum ImageResizeMode
    {
        ScaleToFit,
        ScaleAndCrop,
        StretchToFill,
    }

    public partial class Image : Widget
    {
        [Prop]
        public Behavior<string> TexturePath { get; set; }

        [Prop]
        public Behavior<Texture2D> TextureInstance { get; set; }

        [Prop]
        public Behavior<string> Tooltip { get; set; }

        [Prop]
        public Behavior<Color> TintColor { get; set; } = Color.white;

        [Prop]
        public Behavior<float> BorderRadius { get; set; } = 0f;

        [Prop]
        public Behavior<float> BorderTopLeftRadius { get; set; } = float.NaN;

        [Prop]
        public Behavior<float> BorderTopRightRadius { get; set; } = float.NaN;

        [Prop]
        public Behavior<float> BorderBottomRightRadius { get; set; } = float.NaN;

        [Prop]
        public Behavior<float> BorderBottomLeftRadius { get; set; } = float.NaN;

        [Prop]
        public Behavior<ImageResizeMode> ResizeMode { get; set; } = ImageResizeMode.ScaleToFit;

        [State]
        protected Behavior<Texture2D> ResolvedTexture { get; set; }

        [State]
        protected Behavior<string> LastResolvedPath { get; set; }

        [State]
        protected Behavior<Texture2D> LastResolvedInstance { get; set; }

        [Prop]
        public Behavior<Rect> UV { get; set; } = new Rect(0f, 0f, 1f, 1f);

        public Image()
        {
            FlexShrink = 0f;
        }

        protected override YogaMeasureFunc MeasureFunc =>
            (node, width, widthMode, height, heightMode) =>
            {
                ResolveTexture();
                if (
                    ResolvedTexture.Value == null
                    || (ResolvedTexture.Value.width <= 0 && ResolvedTexture.Value.height <= 0)
                )
                {
                    return new YogaSize(0, 0);
                }

                float intrinsicWidth = ResolvedTexture.Value.width * Mathf.Abs(UV.Value.width);
                float intrinsicHeight = ResolvedTexture.Value.height * Mathf.Abs(UV.Value.height);
                float intrinsicAspectRatio =
                    (intrinsicHeight > 0) ? intrinsicWidth / intrinsicHeight : 0;

                bool aspectRatioDefinedInStyle = AspectRatio.Value != default;
                float aspectRatio = aspectRatioDefinedInStyle
                    ? AspectRatio.Value
                    : intrinsicAspectRatio;

                float desiredWidth = -1;
                float desiredHeight = -1;

                bool styleWidthDefined =
                    Width.Value.Unit != Unit.Undefined && Width.Value.Unit == Unit.Point;
                bool styleHeightDefined =
                    Height.Value.Unit != Unit.Undefined && Height.Value.Unit == Unit.Point;

                if (styleWidthDefined)
                    desiredWidth = Width.Value.Value;
                if (styleHeightDefined)
                    desiredHeight = Height.Value.Value;

                float resultWidth = 0;
                float resultHeight = 0;

                if (styleWidthDefined && styleHeightDefined)
                {
                    resultWidth = desiredWidth;
                    resultHeight = desiredHeight;
                }
                else if (aspectRatio > 0)
                {
                    if (styleWidthDefined)
                    {
                        resultWidth = desiredWidth;
                        resultHeight = resultWidth / aspectRatio;
                    }
                    else if (styleHeightDefined)
                    {
                        resultHeight = desiredHeight;
                        resultWidth = resultHeight * aspectRatio;
                    }
                    else
                    {
                        resultWidth = intrinsicWidth;
                        resultHeight = intrinsicHeight;
                    }
                }
                else
                {
                    resultWidth = intrinsicWidth;
                    resultHeight = intrinsicHeight;
                }

                if (widthMode == MeasureMode.Exactly)
                {
                    resultWidth = width;
                    if (aspectRatio > 0)
                    {
                        resultHeight = resultWidth / aspectRatio;
                    }
                    if (heightMode == MeasureMode.AtMost)
                    {
                        resultHeight = Mathf.Min(resultHeight, height);
                    }
                }
                else if (heightMode == MeasureMode.Exactly)
                {
                    resultHeight = height;
                    if (aspectRatio > 0)
                    {
                        resultWidth = resultHeight * aspectRatio;
                    }
                    if (widthMode == MeasureMode.AtMost)
                    {
                        resultWidth = Mathf.Min(resultWidth, width);
                    }
                }
                else
                {
                    float potentialHeightFromWidth =
                        aspectRatio > 0 ? width / aspectRatio : float.MaxValue;
                    float potentialWidthFromHeight =
                        aspectRatio > 0 ? height * aspectRatio : float.MaxValue;

                    if (aspectRatio > 0)
                    {
                        if (potentialHeightFromWidth <= height)
                        {
                            resultWidth = width;
                            resultHeight = potentialHeightFromWidth;
                        }
                        else
                        {
                            resultHeight = height;
                            resultWidth = potentialWidthFromHeight;
                        }
                    }
                    else
                    {
                        if (widthMode == MeasureMode.AtMost)
                            resultWidth = width;
                        if (heightMode == MeasureMode.AtMost)
                            resultHeight = height;
                    }

                    if (
                        MinWidth.Value.Unit != Unit.Undefined
                        && MinWidth.Value.Unit == Unit.Point
                        && MinWidth.Value.Value >= 0
                    )
                        resultWidth = Mathf.Max(resultWidth, MinWidth.Value.Value);
                    if (
                        MinHeight.Value.Unit != Unit.Undefined
                        && MinHeight.Value.Unit == Unit.Point
                        && MinHeight.Value.Value >= 0
                    )
                        resultHeight = Mathf.Max(resultHeight, MinHeight.Value.Value);
                    if (
                        MaxWidth.Value.Unit != Unit.Undefined
                        && MaxWidth.Value.Unit == Unit.Point
                        && MaxWidth.Value.Value >= 0
                    )
                        resultWidth = Mathf.Min(resultWidth, MaxWidth.Value.Value);
                    if (
                        MaxHeight.Value.Unit != Unit.Undefined
                        && MaxHeight.Value.Unit == Unit.Point
                        && MaxHeight.Value.Value >= 0
                    )
                        resultHeight = Mathf.Min(resultHeight, MaxHeight.Value.Value);
                }

                resultWidth = Mathf.Max(0, resultWidth);
                resultHeight = Mathf.Max(0, resultHeight);

                return new YogaSize(resultWidth, resultHeight);
            };

        public override void OnGUI(Rect calculatedRect)
        {
            ResolveTexture();
            var radii = CornerRadii.Resolve(
                calculatedRect,
                BorderRadius.Value,
                BorderTopLeftRadius.Value,
                BorderTopRightRadius.Value,
                BorderBottomRightRadius.Value,
                BorderBottomLeftRadius.Value
            );

            if (ResolvedTexture.Value != null)
            {
                ImageDrawer.DrawContent(
                    calculatedRect,
                    ResolvedTexture.Value,
                    ResizeMode.Value,
                    UV.Value,
                    TintColor.Value,
                    radii
                );
            }

            if (!string.IsNullOrEmpty(Tooltip.Value))
                TooltipHandler.TipRegion(calculatedRect, Tooltip.Value);
        }

        private void ResolveTexture()
        {
            if (
                TexturePath.Value == LastResolvedPath.Value
                && TextureInstance.Value == LastResolvedInstance.Value
            )
            {
                if (
                    ResolvedTexture.Value != null
                    || (TexturePath.Value == null && TextureInstance.Value == null)
                )
                {
                    return;
                }
            }

            ResolvedTexture.Target = null;

            if (TextureInstance.Value != null)
            {
                ResolvedTexture.Target = TextureInstance.Value;
            }
            else if (!string.IsNullOrEmpty(TexturePath.Value))
            {
                var texture = ContentFinder<Texture2D>.Get(TexturePath.Value, false);
                if (texture == null)
                {
                    Log.Warning("texture.not_found", ("path", TexturePath.Value));
                }
                ResolvedTexture.Target = texture;
            }

            LastResolvedPath.Target = TexturePath.Value;
            LastResolvedInstance.Target = TextureInstance.Value;
        }
    }
}
