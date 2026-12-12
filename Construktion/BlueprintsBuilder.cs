namespace Construktion
{
    using System;
    using System.Collections.Generic;
    using System.Reflection;

    /// <summary>
    /// Grouped configuration for the blueprints added to the pipeline.
    /// Accessed through <see cref="ConstruktionRegistry.Blueprints"/>.
    /// </summary>
    public class BlueprintsBuilder : ConstruktionRegistryBuilder
    {
        internal BlueprintsBuilder(ConstruktionRegistry registry) : base(registry)
        {
        }

        /// <summary>
        /// Add a custom blueprint to the pipeline that will construct an object.
        /// </summary>
        /// <param name="blueprint"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public BlueprintsBuilder Add(Blueprint blueprint)
        {
            Registry.AddBlueprint(blueprint);
            return this;
        }

        /// <summary>
        /// Add a custom blueprint to the pipeline that will construct an object.
        /// </summary>
        public BlueprintsBuilder Add<TBlueprint>() where TBlueprint : Blueprint, new()
        {
            Registry.AddBlueprint<TBlueprint>();
            return this;
        }

        /// <summary>
        /// Add custom blueprints to the pipeline that will construct objects.
        /// </summary>
        /// <param name="blueprints"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public BlueprintsBuilder Add(IEnumerable<Blueprint> blueprints)
        {
            Registry.AddBlueprints(blueprints);
            return this;
        }

        /// <summary>
        /// Add a custom blueprint to the pipeline that will construct an object.
        /// Alias for <see cref="Add(Blueprint)"/>.
        /// </summary>
        /// <param name="blueprint"></param>
        public BlueprintsBuilder AddBlueprint(Blueprint blueprint) => Add(blueprint);

        /// <summary>
        /// Add a custom blueprint to the pipeline that will construct an object.
        /// Alias for <see cref="Add{TBlueprint}()"/>.
        /// </summary>
        public BlueprintsBuilder AddBlueprint<TBlueprint>() where TBlueprint : Blueprint, new()
        {
            Registry.AddBlueprint<TBlueprint>();
            return this;
        }

        /// <summary>
        /// Add custom blueprints to the pipeline that will construct objects.
        /// Alias for <see cref="Add(IEnumerable{Blueprint})"/>.
        /// </summary>
        /// <param name="blueprints"></param>
        public BlueprintsBuilder AddBlueprints(IEnumerable<Blueprint> blueprints) => Add(blueprints);

        /// <summary>
        /// Add an exit blueprint to the pipeline. These blueprints are called
        /// at the end of the chain after all regular blueprints.
        /// </summary>
        /// <param name="blueprint"></param>
        public BlueprintsBuilder AddExit(ExitBlueprint blueprint)
        {
            Registry.AddExitBlueprint(blueprint);
            return this;
        }

        /// <summary>
        /// Add an exit blueprint to the pipeline. These blueprints are called
        /// at the end of the chain after all regular blueprints.
        /// </summary>
        public BlueprintsBuilder AddExit<TExitBlueprint>() where TExitBlueprint : ExitBlueprint, new()
        {
            Registry.AddExitBlueprint<TExitBlueprint>();
            return this;
        }

        /// <summary>
        /// Add an exit blueprint to the pipeline.
        /// Alias for <see cref="AddExit(ExitBlueprint)"/>.
        /// </summary>
        /// <param name="blueprint"></param>
        public BlueprintsBuilder AddExitBlueprint(ExitBlueprint blueprint) => AddExit(blueprint);

        /// <summary>
        /// Add an exit blueprint to the pipeline.
        /// Alias for <see cref="AddExit{TExitBlueprint}()"/>.
        /// </summary>
        public BlueprintsBuilder AddExitBlueprint<TExitBlueprint>() where TExitBlueprint : ExitBlueprint, new()
        {
            Registry.AddExitBlueprint<TExitBlueprint>();
            return this;
        }

        /// <summary>
        /// Adds a blueprint that will use the property's attribute to construct it.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        public BlueprintsBuilder AddPropertyAttribute<T>(Func<T, object> value) where T : Attribute
        {
            Registry.AddPropertyAttribute(value);
            return this;
        }

        /// <summary>
        /// Adds a blueprint that will use the parameter's attribute to construct it.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        public BlueprintsBuilder AddParameterAttribute<T>(Func<T, object> value) where T : Attribute
        {
            Registry.AddParameterAttribute(value);
            return this;
        }

        /// <summary>
        /// Postfixes an email domain to string properties named "Email" or "EmailAddress".
        /// </summary>
        public BlueprintsBuilder AddEmail()
        {
            Registry.AddEmailBlueprint();
            return this;
        }

        /// <summary>
        /// Postfixes an email domain to string properties that match the convention.
        /// </summary>
        /// <param name="convention"></param>
        public BlueprintsBuilder AddEmail(Func<PropertyInfo, bool> convention)
        {
            Registry.AddEmailBlueprint(convention);
            return this;
        }

        /// <summary>
        /// Postfixes an email domain to string properties named "Email" or "EmailAddress".
        /// Alias for <see cref="AddEmail()"/>.
        /// </summary>
        public BlueprintsBuilder AddEmailBlueprint() => AddEmail();

        /// <summary>
        /// Postfixes an email domain to string properties that match the convention.
        /// Alias for <see cref="AddEmail(Func{PropertyInfo, bool})"/>.
        /// </summary>
        /// <param name="convention"></param>
        public BlueprintsBuilder AddEmailBlueprint(Func<PropertyInfo, bool> convention) => AddEmail(convention);
    }
}
