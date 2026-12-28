#load "../fixtures/flexevent.csx"
using FlexVerse;
using FlexVerse.Test.Explorer.Probes;

EventProbe.Clear();
var tree = new WidgetTree(new WidgetEngine());
tree.CreateInstance(new HoverProbe(), null);
Events.Enter(tree, tree.GetRootInstance());
Events.Seen("hover:enter");
Events.Leave(tree, tree.GetRootInstance());
Events.Seen("hover:leave");
