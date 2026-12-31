#load "../lib/assert.csx"
using System;
using System.Linq;
using System.Reflection;
using Verse;

var loaded = AppDomain.CurrentDomain.GetAssemblies();
Assert.False(loaded.Any(a => a.GetName().Name == "0Harmony"));
var runtimes = loaded.Where(a => a.GetType("FlexVerse.FlexVerseRoot") != null).ToArray();
Console.WriteLine($"runtimes {runtimes.Length}");
foreach (var runtime in runtimes)
{
    var version = runtime.GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion;
    Console.WriteLine($"runtime {runtime.GetName().Name} {version}");
    var root = runtime.GetType("FlexVerse.FlexVerseRoot");
    Assert.True(GenTypes.AllTypes.Contains(root));
    Assert.NotNull(root.GetProperty("Instance").GetValue(null));
    var handles = LoadedModManager.ModHandles.Where(m => m.GetType().Assembly == runtime).ToArray();
    if (runtime.GetName().Name == "FlexVerse")
    {
        Assert.Equal(1, handles.Length);
        Assert.Equal(runtime.GetType("FlexVerse.FlexVerseMod"), handles[0].GetType());
        Assert.Equal("alx.flexverse", handles[0].Content.PackageId);
    }
    else
    {
        Assert.Null(runtime.GetType("FlexVerse.FlexVerseMod"));
        Assert.Equal(0, handles.Length);
    }
}
while (Find.WindowStack.TryRemoveAssignableFromType(typeof(Dialog_MessageBox), doCloseSound: false)) { }
var windows = new List<Window>();
try
{
    foreach (var mod in LoadedModManager.RunningMods)
    {
        foreach (var assembly in mod.assemblies.loadedAssemblies)
        {
            var type = assembly.GetType("Consumer.Probe");
            if (type == null) continue;
            // Page_ModsConfig selects the first handle matching the mod package.
            var handles = LoadedModManager.ModHandles
                .Where(m => mod.ModMetaData.SamePackageId(m.Content.PackageId)).ToArray();
            Assert.Equal(1, handles.Length, mod.PackageId);
            Assert.Equal(assembly.GetType("Consumer.ConsumerMod"), handles[0].GetType());
            Assert.Equal(mod.PackageId, handles[0].SettingsCategory());
            var root = (Type)type.GetProperty("Runtime").GetValue(null);
            Assert.True(runtimes.Any(a => object.ReferenceEquals(a, root.Assembly)));
            Console.WriteLine($"binding {assembly.GetName().Name} {root.Assembly.GetName().Name}");
            Assert.Equal(1, (int)type.GetProperty("Roots").GetValue(null));
            var window = (Window)Activator.CreateInstance(type);
            Find.WindowStack.Add(window);
            windows.Add(window);
        }
    }

    // All probes occupy the same rectangle. Closing the top one exposes the next.
    while (windows.Count > 0)
    {
        await Rwh.WaitFrames(8);
        var top = windows.Last();
        Assert.True(Find.WindowStack.GetsInput(top));
        var point = top.windowRect.center * Prefs.UIScale;
        await Rwh.Mouse.Click((int)point.x, (int)point.y);
        await Rwh.WaitFrames(4);
        foreach (var window in windows)
        {
            var type = window.GetType();
            var name = type.Assembly.GetName().Name;
            Assert.True(Find.WindowStack.IsOpen(window), name);
            Assert.Equal(window == top ? 1 : 0, (int)type.GetField("Clicks").GetValue(window), name);
            Assert.True((int)type.GetProperty("Frames").GetValue(window) >= 2, name);
            Assert.False((bool)type.GetProperty("Duplicate").GetValue(window), name);
        }
        top.Close();
        windows.RemoveAt(windows.Count - 1);
    }
}
finally
{
    foreach (var window in windows) window.Close();
}
