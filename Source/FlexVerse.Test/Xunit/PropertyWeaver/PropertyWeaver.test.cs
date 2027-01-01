// parents: @.frostline/graph/s-xunit.xml

using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Xunit;

namespace FlexVerse.Test.PropertyWeaver
{
    /// <summary>
    /// Runs the real PropertyWeaver over real fixture assemblies compiled
    /// on disk, then reopens the woven assembly
    /// with Mono.Cecil and asserts on the woven members/IL.
    /// </summary>
    public class PropertyWeaverTests : IDisposable
    {
        private readonly WeaveFixture weave = new("flexverse-weaver-");

        public void Dispose() => weave.Dispose();

        private const string FixtureWithCounterpart = """
            using FlexVerse;

            namespace FVWeave
            {
                public class SampleFixture
                {
                    [Prop] public Behavior<float> MyProp { get; set; }
                    public Behavior<float> _MyProp { get; set; }
                }
            }
            """;

        private const string FixtureWithoutCounterpart = """
            using FlexVerse;

            namespace FVWeave
            {
                public class OrphanFixture
                {
                    [Prop] public Behavior<float> Orphan { get; set; }
                }
            }
            """;

        private const string PlainFixture = """
            namespace FVWeave
            {
                public class PlainFixture
                {
                    public int Answer { get; set; }
                }
            }
            """;

        private const string ContextFixture = """
            using FlexVerse;

            namespace FVWeave
            {
                public class ContextFixture
                {
                    [Context] public Behavior<int> Accent { get; set; }
                    public Behavior<int> _Accent { get; set; }
                }
            }
            """;

        private const string GenericFixture = """
            using FlexVerse;

            namespace FVWeave
            {
                public partial class GenericWidget<T> : Widget
                {
                    [Prop] public Behavior<float> Speed { get; set; }
                    public Behavior<float> _Speed { get; set; }
                }
            }
            """;

        [Fact]
        public void WovenGetter_IsRedirectedToCounterpartViaSingleCall()
        {
            var assembly = weave.Compile(FixtureWithCounterpart, "GetterILFixture", true);
            weave.RunWeaver(assembly);

            using var module = weave.OpenModule(assembly);
            var getter = WeaveFixture.GetProperty(module, "SampleFixture", "MyProp").GetMethod;

            Assert.Equal(3, getter.Body.Instructions.Count);
            Assert.Equal(OpCodes.Ldarg_0, getter.Body.Instructions[0].OpCode);
            var call = getter.Body.Instructions[1];
            Assert.Equal(OpCodes.Call, call.OpCode);
            Assert.Contains("::get__MyProp(", call.Operand.ToString());
            Assert.Equal(OpCodes.Ret, getter.Body.Instructions[2].OpCode);
        }

        [Fact]
        public void WovenSetter_IsRedirectedToCounterpartWithLoadedValue()
        {
            var assembly = weave.Compile(FixtureWithCounterpart, "SetterILFixture", true);
            weave.RunWeaver(assembly);

            using var module = weave.OpenModule(assembly);
            var setter = WeaveFixture.GetProperty(module, "SampleFixture", "MyProp").SetMethod;

            Assert.Equal(4, setter.Body.Instructions.Count);
            Assert.Equal(OpCodes.Ldarg_0, setter.Body.Instructions[0].OpCode);
            Assert.Equal(OpCodes.Ldarg_1, setter.Body.Instructions[1].OpCode);
            Assert.Equal(OpCodes.Call, setter.Body.Instructions[2].OpCode);
            Assert.Contains("::set__MyProp(", setter.Body.Instructions[2].Operand.ToString());
            Assert.Equal(OpCodes.Ret, setter.Body.Instructions[3].OpCode);
        }

        [Fact]
        public void FixtureWithoutGeneratedCounterpart_IsReportedAsError_AndLeftUnwoven()
        {
            var assembly = weave.Compile(FixtureWithoutCounterpart, "OrphanILFixture", true);
            var result = weave.RunWeaver(assembly);

            Assert.True(
                result.Errors.Any(m =>
                    m.Contains("Could not find the source-generated property counterpart")
                    && m.Contains("OrphanFixture::Orphan")
                ),
                "Expected a missing-counterpart error, got: ["
                    + string.Join(" | ", result.Errors)
                    + "] warnings: ["
                    + string.Join(" | ", result.Warnings)
                    + "]"
            );

            using var module = weave.OpenModule(assembly);
            var getter = WeaveFixture.GetProperty(module, "OrphanFixture", "Orphan").GetMethod;

            Assert.Equal(3, getter.Body.Instructions.Count);
            Assert.Equal(OpCodes.Ldfld, getter.Body.Instructions[1].OpCode);
        }

        [Fact]
        public void FixtureWithoutFlexVerseReference_AbortsWeavingWithMissingTypeError()
        {
            var assembly = weave.Compile(PlainFixture, "PlainFixture", false);
            var result = weave.RunWeaver(assembly);

            Assert.Contains(
                result.Errors,
                m => m.Contains("Could not find required type 'FlexVerse.Widget'")
            );

            using var module = weave.OpenModule(assembly);
            var getter = WeaveFixture.GetProperty(module, "PlainFixture", "Answer").GetMethod;
            Assert.Equal(OpCodes.Ldfld, getter.Body.Instructions[1].OpCode);
        }

        [Fact]
        public void NonTargetProperties_InClassesWithoutFlexProperties_AreLeftUntouched()
        {
            var assembly = weave.Compile(FixtureWithCounterpart, "MixedFixture", true);
            weave.RunWeaver(assembly);

            using var module = weave.OpenModule(assembly);
            var counterGetter = WeaveFixture
                .GetProperty(module, "SampleFixture", "_MyProp")
                .GetMethod;

            Assert.Equal(3, counterGetter.Body.Instructions.Count);
            Assert.Equal(OpCodes.Ldfld, counterGetter.Body.Instructions[1].OpCode);
        }

        [Fact]
        public void ContextAttributeAccessors_AreRedirectedToGeneratedCounterparts()
        {
            var assembly = weave.Compile(ContextFixture, "ContextILFixture", true);
            weave.RunWeaver(assembly);

            using var module = weave.OpenModule(assembly);
            var getter = WeaveFixture.GetProperty(module, "ContextFixture", "Accent").GetMethod;
            var setter = WeaveFixture.GetProperty(module, "ContextFixture", "Accent").SetMethod;

            Assert.Equal(OpCodes.Call, getter.Body.Instructions[1].OpCode);
            Assert.Contains("::get__Accent(", getter.Body.Instructions[1].Operand.ToString());
            Assert.Equal(OpCodes.Call, setter.Body.Instructions[2].OpCode);
            Assert.Contains("::set__Accent(", setter.Body.Instructions[2].Operand.ToString());
        }

        [Fact]
        public void GenericWidget_AccessorsCallCounterpartOnClosedGenericOwner()
        {
            var assembly = weave.Compile(GenericFixture, "GenericWidgetILFixture", true);
            weave.RunWeaver(assembly);

            using var module = weave.OpenModule(assembly);
            var getter = WeaveFixture.GetProperty(module, "GenericWidget`1", "Speed").GetMethod;

            Assert.Equal(3, getter.Body.Instructions.Count);
            Assert.Equal(OpCodes.Ldarg_0, getter.Body.Instructions[0].OpCode);
            Assert.Equal(OpCodes.Call, getter.Body.Instructions[1].OpCode);
            var call = Assert.IsType<MethodReference>(getter.Body.Instructions[1].Operand);
            Assert.Contains("::get__Speed(", call.ToString());
            var owner = Assert.IsType<GenericInstanceType>(call.DeclaringType);
            Assert.Equal("FVWeave.GenericWidget`1", owner.ElementType.FullName);
            Assert.Single(owner.GenericArguments);
            Assert.Equal(OpCodes.Ret, getter.Body.Instructions[2].OpCode);
        }
    }
}
