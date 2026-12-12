namespace Construktion.Tests.Registry
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Shouldly;

    public class GroupedRegistryTests
    {
        private readonly ConstruktionRegistry registry;
        private readonly Construktion construktion;

        public GroupedRegistryTests()
        {
            registry = new ConstruktionRegistry();
            construktion = new Construktion();
        }

        public void blueprints_group_should_add_blueprints()
        {
            registry.Blueprints
                .Add(new StringOneBlueprint())
                .Add<StringTwoBlueprint>();

            var result = construktion.Apply(registry).Construct<string>();

            result.ShouldBe("StringOne");
        }

        public void blueprints_group_should_support_chaining_into_other_groups()
        {
            registry.Blueprints
                .Add(new StringOneBlueprint())
                .Constants.EnumerableCount(2);

            construktion.Apply(registry);

            construktion.Construct<string>().ShouldBe("StringOne");
            construktion.ConstructMany<int>().Count().ShouldBe(2);
        }

        public void blueprints_group_should_add_exit_and_email_blueprints()
        {
            registry.Blueprints
                .AddEmail()
                .AddExit<StringExitBlueprint>();

            var result = construktion.Apply(registry).Construct<Foo>();

            result.Email.ShouldContain("@");
            result.Name.ShouldEndWith("Exit");
        }

        public void properties_group_should_omit_properties()
        {
            registry.Properties
                .OmitIds()
                .Omit(typeof(List<>))
                .Omit(p => p.Name.EndsWith("_Idx"), typeof(string));

            var foo = construktion.Apply(registry).Construct<Foo>();

            foo.FooId.ShouldBe(0);
            foo.ListInts.ShouldBe(null);
            foo.String_Idx.ShouldBe(null);
        }

        public void properties_group_should_construct_using_a_supplied_function()
        {
            registry.Properties
                .Omit(p => p.Name == "Ignored")
                .ConstructUsing(p => p.Name == "Credits", () => 42);

            var foo = construktion.Apply(registry).Construct<Foo>();

            foo.Credits.ShouldBe(42);
            foo.Ignored.ShouldBe(0);
        }

        public void properties_group_should_omit_virtual_and_private_setter_properties()
        {
            registry.Properties
                .OmitVirtualProperties()
                .ConstructPrivateSetters();

            var foo = construktion.Apply(registry).Construct<Foo>();

            foo.VirtualInt.ShouldBe(0);
            foo.PrivateSetter.ShouldNotBeNullOrWhiteSpace();
        }

        public void constants_group_should_configure_the_issue_example()
        {
            registry.Constants
                .ThrowOnRecursion(true)
                .EnumerableCount(5);

            construktion.Apply(registry);

            construktion.ConstructMany<int>().Count().ShouldBe(5);
            Exception<Exception>.ShouldBeThrownBy(() => construktion.Construct<Parent>());
        }

        public void constants_group_should_validate_the_enumerable_count()
        {
            Exception<ArgumentException>.ShouldBeThrownBy(() => registry.Constants.EnumerableCount(-1));
        }

        public void constants_group_should_configure_recursion_limit_and_max_depth()
        {
            registry.Constants.RecursionLimit(1).MaxDepth(1);

            var result = construktion.Apply(registry).Construct<LevelOne>();

            result.LevelTwo.ShouldNotBe(null);
            result.LevelTwo.Name.ShouldBe(null);
        }

        public void types_group_should_register_substitutions_and_instances()
        {
            var instance = new Foo2 { FooId = -1 };

            registry.Types
                .Register<IFoo, Foo>()
                .UseInstance<IFoo>(instance);

            var result = construktion.Apply(registry).Construct<IFoo>();

            result.GetHashCode().ShouldBe(instance.GetHashCode());
        }

        public void constructors_group_should_select_the_ctor()
        {
            registry.Constructors.UseGreedyCtor().UseModestCtor();

            var result = construktion.Apply(registry).Construct<MultiCtor>();

            result.UsedModestCtor.ShouldBe(true);
        }

        public void grouped_api_should_work_from_a_registry_subclass()
        {
            var result = new Construktion().Apply(new GroupedRegistry()).Construct<string>();

            result.ShouldBe("StringOne");
        }

        public void grouped_api_should_work_in_a_configuration_lambda()
        {
            var result = construktion.Apply(x => x.Blueprints.Add<StringOneBlueprint>())
                                     .Construct<string>();

            result.ShouldBe("StringOne");
        }

        public class StringOneBlueprint : AbstractBlueprint<string>
        {
            public override string Construct(ConstruktionContext context, ConstruktionPipeline pipeline) => "StringOne";
        }

        public class StringTwoBlueprint : AbstractBlueprint<string>
        {
            public override string Construct(ConstruktionContext context, ConstruktionPipeline pipeline) => "StringTwo";
        }

        public class StringExitBlueprint : AbstractExitBlueprint<string>
        {
            public override string Construct(string item, ConstruktionPipeline pipeline) => item + "Exit";
        }

        public class GroupedRegistry : ConstruktionRegistry
        {
            public GroupedRegistry()
            {
                Blueprints.Add<StringOneBlueprint>();
                Properties.OmitIds();
                Constants.EnumerableCount(2);
            }
        }

        public interface IFoo { }

        public class Foo : IFoo
        {
            public int FooId { get; set; }
            public string Email { get; set; }
            public string Name { get; set; }
            public string String_Idx { get; set; }
            public int Credits { get; set; }
            public int Ignored { get; set; }
            public List<int> ListInts { get; set; }
            public virtual int VirtualInt { get; set; }
            public string PrivateSetter { get; private set; }
        }

        public class Foo2 : IFoo
        {
            public int FooId { get; set; }
        }

        public class Parent
        {
            public string Name { get; set; }
            public Child Child { get; set; }
        }

        public class Child
        {
            public string Name { get; set; }
            public Parent RecursiveParent { get; set; }
        }

        public class LevelOne
        {
            public string Name { get; set; }
            public LevelTwo LevelTwo { get; set; }
        }

        public class LevelTwo
        {
            public string Name { get; set; }
            public LevelThree LevelThree { get; set; }
        }

        public class LevelThree
        {
            public string Name { get; set; }
        }

        public class MultiCtor
        {
            public bool UsedModestCtor { get; }
            public bool UsedGreedyCtor { get; }

            public MultiCtor(string one)
            {
                UsedModestCtor = true;
            }

            public MultiCtor(string one, string two)
            {
                UsedGreedyCtor = true;
            }
        }
    }
}
