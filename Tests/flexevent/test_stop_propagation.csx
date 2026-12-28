#load "../fixtures/flexevent.csx"
using FlexVerse;
using FlexVerse.Test.Explorer.Probes;

EventProbe.Clear();
var tree = Events.Tree(new StopParent(), new StopChild(), new StopGrandchild());
Events.MouseDown(tree, Events.Grandchild(tree));
Events.Seen("stop:grandchild");
Events.NotSeen("stop:child");
Events.NotSeen("stop:parent");
