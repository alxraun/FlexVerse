// parents: @.frostline/graph/s-xunit.xml

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.PortableExecutable;
using FlexVerse.Weaver;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Xunit;

namespace FlexVerse.Test.PropertyWeaver
{
    /// <summary>
    /// Exercises the standalone Mono.Cecil file-level weaver: reference
    /// resolution from MSBuild's compile references, portable PDB preservation
    /// and explicit failure diagnostics.
    /// </summary>
    public class PropertyWeaverSymbolsTests : IDisposable
    {
        private readonly WeaveFixture weave = new("flexverse-symbols-weaver-");

        public void Dispose() => weave.Dispose();

        private const string SymbolFixture = """
            using FlexVerse;

            namespace FVWeave
            {
                public class SymbolFixture
                {
                    [FVP] public Behavior<float> Health { get; set; }
                    public Behavior<float> _Health { get; set; }

                    public int Add(int left, int right)
                    {
                        var sum = left + right;
                        return sum;
                    }
                }
            }
            """;

        private const string OrphanFixture = """
            using FlexVerse;

            namespace FVWeave
            {
                public class SymbolOrphanFixture
                {
                    [FVP] public Behavior<float> Health { get; set; }
                }
            }
            """;

        [Fact]
        public void AssemblyWeaver_PreservesPortableSymbols_AndResolvesFlexVerseFromReferences()
        {
            var assembly = weave.Compile(
                SymbolFixture,
                "SymbolFixture",
                referenceFlexVerse: true,
                emitSymbols: true
            );
            var pdb = Path.ChangeExtension(assembly, ".pdb");
            Assert.True(File.Exists(pdb));

            // Remove the fixture-local FlexVerse.dll so resolution must use the
            // reference paths supplied by MSBuild.
            File.Delete(Path.Combine(weave.DirectoryPath, "FlexVerse.dll"));

            var errors = new List<string>();
            var succeeded = AssemblyWeaver.Weave(
                assembly,
                TestPaths.FlexVerseFixtureRefs(),
                _ => { },
                _ => { },
                errors.Add
            );

            Assert.True(succeeded, "Weaving failed: " + string.Join(" | ", errors));
            Assert.Empty(errors);
            Assert.True(File.Exists(pdb));

            using (var peStream = File.OpenRead(assembly))
            using (var peReader = new PEReader(peStream))
            {
                var codeView = peReader
                    .ReadDebugDirectory()
                    .Single(e => e.Type == DebugDirectoryEntryType.CodeView);
                var codeViewData = peReader.ReadCodeViewDebugDirectoryData(codeView);
                Assert.Equal("SymbolFixture.pdb", codeViewData.Path);
                Assert.True(
                    File.Exists(Path.Combine(Path.GetDirectoryName(assembly)!, codeViewData.Path))
                );
            }

            using var module = weave.OpenModule(assembly, readSymbols: true);
            Assert.True(module.HasSymbols);

            var type = module.GetType("FVWeave.SymbolFixture");
            var getter = type.Properties.Single(p => p.Name == "Health").GetMethod;
            Assert.Equal(3, getter.Body.Instructions.Count);
            Assert.Equal(OpCodes.Ldarg_0, getter.Body.Instructions[0].OpCode);
            Assert.Equal(OpCodes.Call, getter.Body.Instructions[1].OpCode);
            Assert.Contains("::get__Health(", getter.Body.Instructions[1].Operand.ToString());
            Assert.Equal(OpCodes.Ret, getter.Body.Instructions[2].OpCode);
            Assert.NotEmpty(getter.DebugInformation.SequencePoints);

            var add = type.Methods.Single(m => m.Name == "Add");
            Assert.NotEmpty(add.DebugInformation.SequencePoints);
            Assert.Contains(add.DebugInformation.SequencePoints, sp => sp.StartLine == 12);
        }

        [Fact]
        public void AssemblyWeaver_MissingCounterpart_FailsAndLeavesAssemblyUnchanged()
        {
            var assembly = weave.Compile(OrphanFixture, "SymbolOrphanFixture");
            var before = File.ReadAllBytes(assembly);

            var errors = new List<string>();
            var succeeded = AssemblyWeaver.Weave(
                assembly,
                TestPaths.FlexVerseFixtureRefs(),
                _ => { },
                _ => { },
                errors.Add
            );

            Assert.False(succeeded);
            Assert.Contains(
                errors,
                message =>
                    message.Contains("Could not find the source-generated property counterpart")
                    && message.Contains("SymbolOrphanFixture::Health")
            );
            Assert.Equal(before, File.ReadAllBytes(assembly));
        }

        [Fact]
        public void AssemblyWeaver_PreservesEmbeddedSymbols()
        {
            var assembly = weave.Compile(
                SymbolFixture,
                "EmbeddedSymbolFixture",
                referenceFlexVerse: true,
                emitSymbols: true,
                embeddedSymbols: true
            );
            var pdb = Path.ChangeExtension(assembly, ".pdb");
            Assert.False(File.Exists(pdb));

            var errors = new List<string>();
            var succeeded = AssemblyWeaver.Weave(
                assembly,
                TestPaths.FlexVerseFixtureRefs(),
                _ => { },
                _ => { },
                errors.Add
            );

            Assert.True(succeeded, "Weaving failed: " + string.Join(" | ", errors));
            Assert.False(File.Exists(pdb));

            using (var peStream = File.OpenRead(assembly))
            using (var peReader = new PEReader(peStream))
            {
                var entries = peReader.ReadDebugDirectory();
                Assert.Contains(
                    entries,
                    e => e.Type == DebugDirectoryEntryType.EmbeddedPortablePdb
                );
                var codeView = entries.Single(e => e.Type == DebugDirectoryEntryType.CodeView);
                var codeViewData = peReader.ReadCodeViewDebugDirectoryData(codeView);
                Assert.Equal("EmbeddedSymbolFixture.pdb", codeViewData.Path);
            }

            using var module = weave.OpenModule(assembly, readSymbols: true);
            Assert.True(module.HasSymbols);
            Assert.IsType<EmbeddedPortablePdbReader>(module.SymbolReader);
            var getter = module
                .GetType("FVWeave.SymbolFixture")
                .Properties.Single(p => p.Name == "Health")
                .GetMethod;
            Assert.Equal(OpCodes.Call, getter.Body.Instructions[1].OpCode);
            Assert.Contains("::get__Health(", getter.Body.Instructions[1].Operand.ToString());
            Assert.NotEmpty(getter.DebugInformation.SequencePoints);
        }

        [Fact]
        public void AssemblyWeaver_NoSymbols_WeavesWithoutPdb()
        {
            var assembly = weave.Compile(SymbolFixture, "NoSymbolFixture");
            var pdb = Path.ChangeExtension(assembly, ".pdb");
            Assert.False(File.Exists(pdb));

            var errors = new List<string>();
            var succeeded = AssemblyWeaver.Weave(
                assembly,
                TestPaths.FlexVerseFixtureRefs(),
                _ => { },
                _ => { },
                errors.Add
            );

            Assert.True(succeeded, "Weaving failed: " + string.Join(" | ", errors));
            Assert.False(File.Exists(pdb));

            using var module = weave.OpenModule(assembly);
            Assert.False(module.HasSymbols);
            var getter = module
                .GetType("FVWeave.SymbolFixture")
                .Properties.Single(p => p.Name == "Health")
                .GetMethod;
            Assert.Equal(OpCodes.Call, getter.Body.Instructions[1].OpCode);
            Assert.Contains("::get__Health(", getter.Body.Instructions[1].Operand.ToString());
        }
    }
}
