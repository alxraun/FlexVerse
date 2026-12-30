// parents: @.frostline/graph/m-property-weaver.xml

using System;
using System.Collections.Generic;
using System.IO;
using Mono.Cecil;
using Mono.Cecil.Cil;

namespace FlexVerse.Weaver
{
    /// <summary>Reads, weaves and rewrites a compiled assembly with symbols.</summary>
    public static class AssemblyWeaver
    {
        /// <summary>Weaves an assembly in place.</summary>
        public static bool Weave(
            string assemblyPath,
            IEnumerable<string>? referencePaths,
            Action<string> info,
            Action<string> warning,
            Action<string> error
        )
        {
            if (string.IsNullOrWhiteSpace(assemblyPath))
            {
                error("FlexVerse.Weaver: assembly path is empty.");
                return false;
            }

            var fullPath = Path.GetFullPath(assemblyPath);
            if (!File.Exists(fullPath))
            {
                error($"FlexVerse.Weaver: assembly not found at '{fullPath}'.");
                return false;
            }

            var directory = Path.GetDirectoryName(fullPath)!;
            var pdbPath = Path.ChangeExtension(fullPath, ".pdb");
            var tempAssembly = Path.Combine(
                directory,
                Path.GetFileNameWithoutExtension(fullPath)
                    + ".flexverse-weave"
                    + Path.GetExtension(fullPath)
            );
            var tempPdb = Path.ChangeExtension(tempAssembly, ".pdb");

            try
            {
                DeleteIfExists(tempAssembly);
                DeleteIfExists(tempPdb);

                using var resolver = new ReferenceAssemblyResolver(referencePaths, directory);
                using (
                    var module = ModuleDefinition.ReadModule(
                        fullPath,
                        new ReaderParameters
                        {
                            AssemblyResolver = resolver,
                            InMemory = true,
                            ReadSymbols = true,
                            SymbolReaderProvider = new DefaultSymbolReaderProvider(false),
                            ThrowIfSymbolsAreNotMatching = true,
                        }
                    )
                )
                {
                    var hasSymbols = module.HasSymbols;
                    var writePortableSymbolsToMemory =
                        hasSymbols
                        && module.SymbolReader?.GetWriterProvider() is PortablePdbWriterProvider;
                    var weaver = new PropertyWeaver
                    {
                        ModuleDefinition = module,
                        AssemblyFilePath = fullPath,
                        InfoHandler = info,
                        WarningHandler = warning,
                        ErrorHandler = error,
                    };

                    weaver.Execute();
                    if (weaver.ErrorCount > 0)
                        return false;
                    if (!weaver.Changed)
                        return true;

                    if (writePortableSymbolsToMemory)
                    {
                        using var symbolStream = new MemoryStream();
                        module.Write(
                            tempAssembly,
                            new WriterParameters
                            {
                                WriteSymbols = true,
                                SymbolWriterProvider = new PortablePdbWriterProvider(),
                                SymbolStream = symbolStream,
                            }
                        );
                        File.WriteAllBytes(tempPdb, symbolStream.ToArray());
                    }
                    else
                    {
                        module.Write(
                            tempAssembly,
                            new WriterParameters { WriteSymbols = hasSymbols }
                        );
                    }

                    ReplaceFile(tempAssembly, fullPath);
                    if (hasSymbols && File.Exists(tempPdb))
                    {
                        ReplaceFile(tempPdb, pdbPath);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                error(
                    $"FlexVerse.Weaver failed for '{fullPath}': {ex.GetType().Name}: {ex.Message}"
                );
                return false;
            }
            finally
            {
                DeleteIfExists(tempAssembly);
                DeleteIfExists(tempPdb);
            }
        }

        private static void DeleteIfExists(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        private static void ReplaceFile(string source, string target)
        {
            DeleteIfExists(target);
            File.Move(source, target);
        }
    }
}
