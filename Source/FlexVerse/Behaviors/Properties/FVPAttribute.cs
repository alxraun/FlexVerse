// parents: @.frostline/graph/m-widget.xml

using System;

namespace FlexVerse
{
    /// <summary>Marks a Behavior-typed property as a reactive FlexVerse property shared by widgets and FVP owners. (M-WIDGET)</summary>
    [AttributeUsage(AttributeTargets.Property, Inherited = true, AllowMultiple = false)]
    public class FVPAttribute : Attribute { }
}
