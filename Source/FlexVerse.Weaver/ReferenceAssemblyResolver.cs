// parents: @.frostline/graph/m-property-weaver.xml

using System;
using System.Collections.Generic;
using System.IO;
using Mono.Cecil;

namespace FlexVerse.Weaver
{
    /// <summary>Resolves references from the consumer's compile reference set.</summary>
    internal sealed class ReferenceAssemblyResolver : IAssemblyResolver
    {
        private readonly Dictionary<string, string> _referencesByName = new(
            StringComparer.OrdinalIgnoreCase
        );
        private readonly Dictionary<string, AssemblyDefinition> _cache = new(
            StringComparer.Ordinal
        );
        private readonly List<AssemblyDefinition> _owned = new();
        private readonly DefaultAssemblyResolver _fallback = new();

        public ReferenceAssemblyResolver(
            IEnumerable<string>? referencePaths,
            string? assemblyDirectory
        )
        {
            if (!string.IsNullOrEmpty(assemblyDirectory))
            {
                _fallback.AddSearchDirectory(assemblyDirectory);
            }

            if (referencePaths == null)
                return;

            foreach (var referencePath in referencePaths)
            {
                if (string.IsNullOrWhiteSpace(referencePath))
                    continue;

                string fullPath;
                try
                {
                    fullPath = Path.GetFullPath(referencePath);
                }
                catch
                {
                    continue;
                }

                if (!File.Exists(fullPath))
                    continue;

                var directory = Path.GetDirectoryName(fullPath);
                if (!string.IsNullOrEmpty(directory))
                {
                    _fallback.AddSearchDirectory(directory);
                }

                var name = Path.GetFileNameWithoutExtension(fullPath);
                if (!_referencesByName.ContainsKey(name))
                {
                    _referencesByName.Add(name, fullPath);
                }
            }
        }

        public AssemblyDefinition Resolve(AssemblyNameReference name)
        {
            return Resolve(name, new ReaderParameters { AssemblyResolver = this });
        }

        public AssemblyDefinition Resolve(AssemblyNameReference name, ReaderParameters parameters)
        {
            lock (_cache)
            {
                if (_cache.TryGetValue(name.Name, out var cached))
                    return cached;

                if (_referencesByName.TryGetValue(name.Name, out var path))
                {
                    var assembly = AssemblyDefinition.ReadAssembly(
                        path,
                        new ReaderParameters { AssemblyResolver = this, ReadSymbols = false }
                    );
                    _cache.Add(name.Name, assembly);
                    _owned.Add(assembly);
                    return assembly;
                }

                var fallbackAssembly = _fallback.Resolve(
                    name,
                    new ReaderParameters { AssemblyResolver = this, ReadSymbols = false }
                );
                _cache.Add(name.Name, fallbackAssembly);
                return fallbackAssembly;
            }
        }

        public void Dispose()
        {
            lock (_cache)
            {
                foreach (var assembly in _owned)
                {
                    assembly.Dispose();
                }
                _owned.Clear();
                _cache.Clear();
                _fallback.Dispose();
            }
        }
    }
}
