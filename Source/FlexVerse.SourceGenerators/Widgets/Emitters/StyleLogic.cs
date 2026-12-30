// parents: @.frostline/graph/m-widget-emitter.xml

namespace FlexVerse.SourceGenerators.Widgets.Emitters
{
    internal static class StyleLogic
    {
        /// <summary>Performs the Generate Style Update operation.</summary>
        public static void GenerateStyleUpdate(
            CodeBuilder cb,
            string propName,
            string valueAccess,
            string nodeAccess
        )
        {
            switch (propName)
            {
                case "Direction":
                case "FlexDirection":
                case "AlignItems":
                case "AlignSelf":
                case "AlignContent":
                case "JustifyContent":
                case "FlexWrap":
                case "Overflow":
                case "PositionType":
                case "Display":
                case "FlexGrow":
                case "FlexShrink":
                case "AspectRatio":
                    cb.Line($"{nodeAccess}.{propName} = {valueAccess};");
                    break;
                case "Width":
                case "Height":
                    GenerateDimensionAutoLogic(cb, propName, valueAccess, nodeAccess);
                    break;
                case "FlexBasis":
                    GenerateFlexBasisLogic(cb, valueAccess, nodeAccess);
                    break;
                case "MinWidth":
                case "MinHeight":
                case "MaxWidth":
                case "MaxHeight":
                    GenerateDimensionLogic(cb, propName, valueAccess, nodeAccess);
                    break;
                case var p when p.StartsWith("Margin"):
                    GenerateEdgeLogic(
                        cb,
                        "Margin",
                        p.Substring("Margin".Length),
                        valueAccess,
                        nodeAccess
                    );
                    break;
                case var p when p.StartsWith("Padding"):
                    GenerateEdgeLogic(
                        cb,
                        "Padding",
                        p.Substring("Padding".Length),
                        valueAccess,
                        nodeAccess
                    );
                    break;
                case var p when p.StartsWith("Border"):
                    GenerateEdgeLogic(
                        cb,
                        "Border",
                        p.Substring("Border".Length),
                        valueAccess,
                        nodeAccess
                    );
                    break;
                case var p when p.StartsWith("Position") && p != "PositionType":
                    GenerateEdgeLogic(
                        cb,
                        "Position",
                        p.Substring("Position".Length),
                        valueAccess,
                        nodeAccess
                    );
                    break;
                default:
                    cb.Line(
                        $"/* WARNING: Unhandled style property '{propName}' for direct application. */"
                    );
                    break;
            }
        }

        private static void GenerateDimensionAutoLogic(
            CodeBuilder cb,
            string propName,
            string valueAccess,
            string nodeAccess
        )
        {
            cb.Line($"var v_dim_auto = {valueAccess};");
            cb.Line(
                $"{nodeAccess}.{propName} = v_dim_auto.IsPoint || v_dim_auto.IsPercent ? v_dim_auto : FlexVerse.Length.Auto;"
            );
        }

        private static void GenerateFlexBasisLogic(
            CodeBuilder cb,
            string valueAccess,
            string nodeAccess
        )
        {
            cb.Line($"var v_fb = {valueAccess};");
            cb.Line(
                $"{nodeAccess}.FlexBasis = v_fb.IsPoint || v_fb.IsPercent ? v_fb : FlexVerse.Length.Auto;"
            );
        }

        private static void GenerateDimensionLogic(
            CodeBuilder cb,
            string propName,
            string valueAccess,
            string nodeAccess
        )
        {
            cb.Line($"var v_dim = {valueAccess};");
            cb.Line(
                $"{nodeAccess}.{propName} = v_dim.IsPoint || v_dim.IsPercent ? v_dim : FlexVerse.Length.Undefined;"
            );
        }

        private static void GenerateEdgeLogic(
            CodeBuilder cb,
            string typePrefix,
            string edgeName,
            string valueAccess,
            string nodeAccess
        )
        {
            var edge = $"FlexVerse.Edge.{MapEdgeToEdge(edgeName)}";
            cb.Line($"var v_edge = {valueAccess};");
            if (typePrefix == "Margin")
            {
                cb.Line(
                    $"{nodeAccess}.SetMargin({edge}, v_edge.IsPoint || v_edge.IsPercent ? v_edge : v_edge.IsAuto ? FlexVerse.Length.Auto : FlexVerse.Length.Undefined);"
                );
                return;
            }
            if (typePrefix == "Border")
            {
                cb.Line(
                    $"{nodeAccess}.SetBorder({edge}, v_edge.IsPoint ? v_edge.Value : float.NaN);"
                );
                return;
            }

            var setter = typePrefix == "Padding" ? "SetPadding" : "SetPosition";
            cb.Line(
                $"{nodeAccess}.{setter}({edge}, v_edge.IsPoint || v_edge.IsPercent ? v_edge : FlexVerse.Length.Undefined);"
            );
        }

        private static string MapEdgeToEdge(string edgeName)
        {
            return edgeName switch
            {
                "Left" => "Left",
                "Top" => "Top",
                "Right" => "Right",
                "Bottom" => "Bottom",
                "Start" => "Start",
                "End" => "End",
                "Horizontal" => "Horizontal",
                "Vertical" => "Vertical",
                _ => "All",
            };
        }
    }
}
