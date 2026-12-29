// parents: @.frostline/graph/m-widget-emitter.xml

using FlexVerse.SourceGenerators.Widgets.Models;

namespace FlexVerse.SourceGenerators.Widgets.Emitters
{
    /// <summary>Dispatches string lookups to the concrete widget's Refs indexer.</summary>
    public sealed class GetProperty : IWidgetMemberEmitter
    {
        public void Emit(CodeBuilder cb, WidgetModel model)
        {
            if (model.IsBase)
                return;

            cb.Line("public override IPropertyRef GetProperty(string key) => Refs[key];");
            cb.Line();
        }
    }
}
