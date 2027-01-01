// parents: @.frostline/graph/m-reactivity-analyzer.xml

using System.Collections.Immutable;
using System.Linq;
using FlexVerse.SourceGenerators.Widgets.Extraction;
using FlexVerse.SourceGenerators.Widgets.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace FlexVerse.SourceGenerators.Widgets.Diagnostics.Rules
{
    /// <summary>Represents the ContextConsumerTypeRule.</summary>
    public sealed class ContextConsumerTypeRule : IRule<INamedTypeSymbol>
    {
        /// <summary>Performs the Check operation.</summary>
        public ImmutableArray<Diagnostic> Check(INamedTypeSymbol symbol)
        {
            ImmutableArray<Diagnostic>.Builder? diagnostics = null;

            foreach (var property in symbol.GetMembers().OfType<IPropertySymbol>())
            {
                if (property.IsStatic || property.Type is not INamedTypeSymbol propertyType)
                {
                    continue;
                }

                if (
                    !AttributeReader.TryResolveKind(property, out var kind, out _)
                    || kind != PropertyKind.InheritedContext
                    || IsSupportedConsumerType(propertyType)
                )
                {
                    continue;
                }

                var propertySyntax = property
                    .DeclaringSyntaxReferences.FirstOrDefault()
                    ?.GetSyntax() as PropertyDeclarationSyntax;
                var initializer = new Initializer(
                    propertySyntax is null
                        ? string.Empty
                        : RoslynUtils.GetInitializer(propertySyntax) ?? string.Empty
                );

                if (initializer.IsDefined)
                {
                    continue;
                }

                var identity = BehaviorReader.Read(propertyType);
                var location =
                    propertySyntax?.Identifier.GetLocation() ?? property.Locations.FirstOrDefault();
                if (identity is null || location is null)
                {
                    continue;
                }

                var replacement = identity.IsGeneric
                    ? $"Behavior<{identity.ArgName}>"
                    : "Behavior";
                diagnostics ??= ImmutableArray.CreateBuilder<Diagnostic>();
                diagnostics.Add(
                    Diagnostic.Create(
                        DiagnosticRules.ContextConsumerMustUseBaseBehavior,
                        location,
                        property.Name,
                        propertyType.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat),
                        replacement
                    )
                );
            }

            return diagnostics?.ToImmutable() ?? ImmutableArray<Diagnostic>.Empty;
        }

        private static bool IsSupportedConsumerType(INamedTypeSymbol typeSymbol)
        {
            var originalDefinition = typeSymbol.OriginalDefinition.ToDisplayString();
            return originalDefinition == "FlexVerse.Behavior"
                || originalDefinition == "FlexVerse.Behavior<T>";
        }
    }
}
