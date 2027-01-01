// parents: @.frostline/graph/m-widget-emitter.xml

using System.Linq;
using FlexVerse.SourceGenerators.Widgets.Models;

namespace FlexVerse.SourceGenerators.Widgets.Emitters
{
    /// <summary>Represents the InheritedContext.</summary>
    public sealed class InheritedContext : IWidgetMemberEmitter
    {
        /// <summary>Performs the Emit operation.</summary>
        public void Emit(CodeBuilder cb, WidgetModel model)
        {
            var contexts = model.GetProperties(PropertyFilter.InheritedContext);
            if (contexts.Any())
            {
                cb.Line("#region InheritedContext");
                foreach (var context in contexts)
                {
                    EmitProperty(cb, context);
                    EmitUpdateFromAncestorMethod(cb, context);
                    cb.Line();
                }
                cb.Line("#endregion");
                cb.Line();
            }
        }

        private void EmitProperty(CodeBuilder cb, PropertyModel prop)
        {
            if (prop.IsOverride)
            {
                return;
            }

            var modifier = prop.IsNew ? "new " : "";

            cb.Line($"protected {modifier}Action {prop.FieldName}Changing;");
            cb.Line($"protected {modifier}Action {prop.FieldName}Changed;");
            if (prop.Reactivity.TriggersUpdate)
            {
                cb.Line($"protected Behavior {prop.FieldName}ContextUpdateSource;");
                cb.Line($"protected Action<float> {prop.FieldName}ContextUpdateHandler;");
            }
            cb.Line($"protected {modifier}{prop.TypeName} {prop.FieldName}{prop.Assignment};");
            cb.Line($"protected {modifier}{prop.TypeName} {prop.LogicName}");
            cb.Block(() =>
            {
                cb.Line("get");
                cb.Block(() => EmitGetter(cb, prop));
                cb.Line();
                cb.Line("set");
                cb.Block(() => EmitSetter(cb, prop));
                cb.Line();
            });
            cb.Line();
        }

        private void EmitGetter(CodeBuilder cb, PropertyModel prop)
        {
            cb.Line($"return {prop.FieldName};");
        }

        private void EmitSetter(CodeBuilder cb, PropertyModel prop)
        {
            cb.Line("var @new = value;");
            cb.Line("switch (this.LifecycleState)");
            cb.Block(() =>
            {
                EmitDefinitionCase(cb, prop);
                EmitInstanceCase(cb, prop);
            });
        }

        private void EmitDefinitionCase(CodeBuilder cb, PropertyModel prop)
        {
            cb.Line("case Widget.Lifecycle.Definition:");
            cb.Indent(() =>
            {
                cb.Line($"{prop.FieldName} = @new;");
                cb.Line("break;");
            });
        }

        private void EmitInstanceCase(CodeBuilder cb, PropertyModel prop)
        {
            cb.Line("case Widget.Lifecycle.Instance:");
            cb.Indent(() =>
            {
                cb.Line($"var @old = {prop.FieldName};");
                cb.Line(
                    "if (!this._isInitializing && @old is not null && @old.SemEquals(@new) == true) return;"
                );
                if (prop.Reactivity.TriggersUpdate)
                {
                    cb.Line($"this.Detach{prop.Name}ContextUpdate();");
                }

                cb.Line(
                    $"FlexVerse.Log.Debug(\"prop.changed\", (\"property\", \"{prop.Name}\"), (\"new\", @new), (\"old\", @old));"
                );

                cb.Line($"{prop.FieldName}Changing?.Invoke();");
                cb.Line($"{prop.FieldName} = @new;");
                cb.Line($"{prop.FieldName}Changed?.Invoke();");
                cb.Line("if (@new is not null)");
                cb.Block(() =>
                {
                    cb.Line("if (@old is not null) @new.UnionWith(@old);");

                    if (prop.Reactivity.TriggersSet)
                    {
                        cb.Line("System.Action onSetAction = () =>");
                        cb.Block(() => EmitOnSetActionBody(cb, prop));
                        cb.Line(";");
                        cb.Line("this.Engine.Post(new SignalInfo(this, onSetAction));");
                    }

                    if (prop.Reactivity.TriggersUpdate)
                    {
                        cb.Line("System.Action onUpdateAction = () =>");
                        cb.Block(() => EmitOnUpdateActionBody(cb, prop));
                        cb.Line(";");
                        cb.Line(
                            $"System.Action<float> contextUpdateHandler = (_) => this.Engine.Post(new SignalInfo(this, onUpdateAction));"
                        );
                        cb.Line($"this.{prop.FieldName}ContextUpdateSource = @new;");
                        cb.Line(
                            $"this.{prop.FieldName}ContextUpdateHandler = contextUpdateHandler;"
                        );
                        cb.Line("@new.OnUpdate += contextUpdateHandler;");
                    }
                });
                cb.Line();
                cb.Line(
                    $"this.Engine.InheritedContextManager.RegisterProvider<{prop.ContextTypeName}>(this, nameof({prop.Name}), @new);"
                );
                cb.Line("break;");
            });
        }

        private void EmitUpdateFromAncestorMethod(CodeBuilder cb, PropertyModel prop)
        {
            if (prop.IsOverride)
            {
                return;
            }

            var modifier = prop.IsNew ? "new " : "";

            cb.Line(
                $"protected {modifier}void {prop.AncestorHookName}({prop.ContextUpdateParameterType} value)"
            );
            cb.Block(() =>
            {
                cb.Line("if (this.LifecycleState != Widget.Lifecycle.Instance) return;");
                if (prop.Reactivity.TriggersUpdate)
                {
                    cb.Line($"this.Detach{prop.Name}ContextUpdate();");
                }
                cb.Line($"{prop.FieldName}Changing?.Invoke();");
                if (prop.ContextUpdateRequiresCast)
                {
                    cb.Line($"{prop.FieldName} = value as {prop.TypeName};");
                }
                else
                {
                    cb.Line($"{prop.FieldName} = value;");
                }
                cb.Line($"{prop.FieldName}Changed?.Invoke();");

                cb.Line("if (value is not null)");
                cb.Block(() =>
                {
                    if (prop.Reactivity.TriggersSet)
                    {
                        cb.Line("System.Action onSetAction = () =>");
                        cb.Block(() => EmitOnSetActionBody(cb, prop));
                        cb.Line(";");
                        cb.Line("this.Engine.Post(new SignalInfo(this, onSetAction));");
                    }

                    if (prop.Reactivity.TriggersUpdate)
                    {
                        cb.Line("System.Action onUpdateAction = () =>");
                        cb.Block(() => EmitOnUpdateActionBody(cb, prop));
                        cb.Line(";");
                        cb.Line(
                            "System.Action<float> contextUpdateHandler = (_) => this.Engine.Post(new SignalInfo(this, onUpdateAction));"
                        );
                        cb.Line($"this.{prop.FieldName}ContextUpdateSource = value;");
                        cb.Line(
                            $"this.{prop.FieldName}ContextUpdateHandler = contextUpdateHandler;"
                        );
                        cb.Line("value.OnUpdate += contextUpdateHandler;");
                    }
                });
            });
            cb.Line();
            if (prop.Reactivity.TriggersUpdate)
            {
                EmitDetachContextUpdate(cb, prop);
            }
        }

        private void EmitDetachContextUpdate(CodeBuilder cb, PropertyModel prop)
        {
            cb.Line($"private void Detach{prop.Name}ContextUpdate()");
            cb.Block(() =>
            {
                cb.Line(
                    $"if (this.{prop.FieldName}ContextUpdateSource is not null && this.{prop.FieldName}ContextUpdateHandler is not null)"
                );
                cb.Block(() =>
                {
                    cb.Line(
                        $"this.{prop.FieldName}ContextUpdateSource.OnUpdate -= this.{prop.FieldName}ContextUpdateHandler;"
                    );
                });
                cb.Line($"this.{prop.FieldName}ContextUpdateSource = null;");
                cb.Line($"this.{prop.FieldName}ContextUpdateHandler = null;");
            });
            cb.Line();
        }

        private void EmitOnSetActionBody(CodeBuilder cb, PropertyModel prop)
        {
            if (prop.Reactivity.ReconcileOnSet)
            {
                cb.Line("this.Engine.ReconcileChildren(this);");
            }
            if (prop.Reactivity.MarkDirtyOnSet)
            {
                cb.Line("this.Engine.MarkNodeAsDirty(this);");
            }
        }

        private void EmitOnUpdateActionBody(CodeBuilder cb, PropertyModel prop)
        {
            if (prop.Reactivity.ReconcileOnUpdate)
            {
                cb.Line("this.Engine.ReconcileChildren(this);");
            }
            if (prop.Reactivity.MarkDirtyOnUpdate)
            {
                cb.Line("this.Engine.MarkNodeAsDirty(this);");
            }
        }

        private static string FormatBool(bool value) => value ? "true" : "false";
    }
}
