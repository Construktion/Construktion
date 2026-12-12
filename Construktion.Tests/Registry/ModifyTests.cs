namespace Construktion.Tests.Registry
{
    using System;
    using Shouldly;

    public class ModifyTests
    {
        public void should_modify_value_after_normal_construction()
        {
            var construktion = new Construktion()
                .Apply(x =>
                {
                    x.ConstructPropertyUsing(prop => prop.Name.Equals("Expiration"), () => new DateTime(2020, 1, 1));
                    x.Modify<DateTime>(prop => prop.Name.Equals("Expiration"), value => value.AddYears(2));
                });

            var foo = construktion.Construct<Foo>();

            foo.Expiration.ShouldBe(new DateTime(2022, 1, 1));
        }

        public void should_only_modify_properties_matching_the_convention()
        {
            var construktion = new Construktion()
                .Apply(x =>
                {
                    x.ConstructPropertyUsing(prop => prop.Name.Equals("Expiration") ||
                                                      prop.Name.Equals("Created"), () => new DateTime(2020, 1, 1));
                    x.Modify<DateTime>(prop => prop.Name.Equals("Expiration"), value => value.AddYears(2));
                });

            var foo = construktion.Construct<Foo>();

            foo.Expiration.ShouldBe(new DateTime(2022, 1, 1));
            foo.Created.ShouldBe(new DateTime(2020, 1, 1));
        }

        public void should_modify_reference_type_properties()
        {
            var construktion = new Construktion()
                .Apply(x =>
                {
                    x.ConstructPropertyUsing(prop => prop.Name == nameof(Foo.Name), () => "Ping");
                    x.Modify<string>(prop => prop.Name == nameof(Foo.Name), value => value + "Pong");
                });

            var foo = construktion.Construct<Foo>();

            foo.Name.ShouldBe("PingPong");
        }

        public void should_modify_all_values_of_the_type_without_a_convention()
        {
            var construktion = new Construktion()
                .Apply(x => x.Modify<string>(value => value + "Modified"));

            construktion.Construct<string>().ShouldEndWith("Modified");
            construktion.Construct<Foo>().Name.ShouldEndWith("Modified");
        }

        public void should_not_modify_other_types()
        {
            var construktion = new Construktion()
                .Apply(x =>
                {
                    x.ConstructPropertyUsing(prop => prop.Name == nameof(Bar.Credits), () => 1);
                    x.ConstructPropertyUsing(prop => prop.Name == nameof(Bar.Name), () => "Ping");
                    x.Modify<int>(prop => prop.Name == nameof(Bar.Name), value => value + 10);
                    x.Modify<string>(prop => prop.Name == nameof(Bar.Credits), value => value + "Pong");
                });

            var bar = construktion.Construct<Bar>();

            bar.Credits.ShouldBe(1);
            bar.Name.ShouldBe("Ping");
        }

        public void should_throw_when_modifier_is_null()
        {
            Should.Throw<ArgumentNullException>(() => new ConstruktionRegistry()
                .Modify<DateTime>(prop => prop.Name.Equals("Expiration"), null));
        }

        public void should_throw_when_convention_is_null()
        {
            Should.Throw<ArgumentNullException>(() => new ConstruktionRegistry()
                .Modify<DateTime>(null, value => value.AddYears(2)));
        }

        public class Foo
        {
            public DateTime Expiration { get; set; }
            public DateTime Created { get; set; }
            public string Name { get; set; }
        }

        public class Bar
        {
            public int Credits { get; set; }
            public string Name { get; set; }
        }
    }
}
