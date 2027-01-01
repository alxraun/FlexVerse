// parents: @.frostline/graph/m-widget-emitter.xml

using FlexVerse.SourceGenerators.Widgets.Models;

namespace FlexVerse.SourceGenerators.Widgets.Emitters
{
    /// <summary>Represents the DeinitInheritedContext.</summary>
    public sealed class DeinitInheritedContext : IWidgetMemberEmitter
    {
        /// <summary>Performs the Emit operation.</summary>
        public void Emit(CodeBuilder cb, WidgetModel model)
        {
            cb.Line("#region DeinitInheritedContext");
            cb.Line($"public {model.LifecycleMethodModifier} void DeinitInheritedContext()");
            cb.Block(() =>
            {
                cb.Line("FlexVerse.Log.Debug(\"context.deinitialized\", (\"widget\", this));");

                if (!model.IsBase)
                {
                    cb.Line("base.DeinitInheritedContext();");
                }

                foreach (var ic in model.GetProperties(PropertyFilter.InheritedContext))
                {
                    if (ic.IsOverride)
                        continue;
                    if (ic.Reactivity.TriggersUpdate)
                    {
                        cb.Line($"this.Detach{ic.Name}ContextUpdate();");
                    }
                    cb.Line(
                        $"this.Engine.InheritedContextManager.ReleaseInheritedContext{ic.ContextTypeArgument}(this, nameof({ic.Name}));"
                    );
                }
            });
            cb.Line();
            cb.Line("#endregion");
            cb.Line();
        }
    }
}
