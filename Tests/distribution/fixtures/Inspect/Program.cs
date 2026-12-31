using Mono.Cecil;
using Mono.Cecil.Cil;
using System.Text.Json;

using var dll = AssemblyDefinition.ReadAssembly(args[0]);
var module = dll.MainModule;
if (args.Length == 3 && args[1] == "--without-entry")
{
    // Create a broken runtime with the same identity for the API compatibility test.
    module.Types.Remove(module.GetType("FlexVerse.FlexVerseMod"));
    dll.Write(args[2]);
    return;
}

var type = module.GetType("Consumer.Probe");
var woven = type != null && new[] { "get", "set" }.All(prefix =>
    type.Methods.Single(m => m.Name == prefix + "_Value").Body.Instructions.Any(i =>
        i.OpCode == OpCodes.Call && ((MethodReference)i.Operand).Name == prefix + "__Value"));
Console.WriteLine(JsonSerializer.Serialize(new {
    dll.Name.Name,
    Version = dll.Name.Version.ToString(),
    Info = dll.CustomAttributes.Single(a => a.AttributeType.Name == "AssemblyInformationalVersionAttribute")
        .ConstructorArguments[0].Value,
    References = module.AssemblyReferences.Select(a => a.Name),
    IsReference = dll.CustomAttributes.Any(a =>
        a.AttributeType.FullName == "System.Runtime.CompilerServices.ReferenceAssemblyAttribute"),
    ModEntries = module.Types.Where(t => t.BaseType?.FullName == "Verse.Mod").Select(t => t.FullName),
    Settings = module.GetType("FlexVerse.FlexVerseSettings") != null ||
        module.GetType("FlexVerse.FlexVerseMod")?.Properties.Any(p => p.Name == "Settings") == true,
    Woven = woven
}));
