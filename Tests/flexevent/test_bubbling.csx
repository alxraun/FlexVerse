#load "../fixtures/flexevent.csx"
using FlexVerse.Test.Explorer.Probes;

EventProbe.Clear();
var tree = Events.Tree(new ProbeParent(), new ProbeChild(), new ProbeGrandchild());
Events.MouseDown(tree, Events.Grandchild(tree));
Events.Seen("click:grandchild");
Events.Seen("click:child");
Events.Seen("click:parent");
