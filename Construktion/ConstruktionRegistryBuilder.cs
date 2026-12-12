namespace Construktion
{
    using System;

    /// <summary>
    /// Base class for the grouped configuration builders exposed by
    /// <see cref="ConstruktionRegistry"/>. Every builder delegates to the
    /// same registry instance and exposes the other groups, so calls can be
    /// chained across groups as well as within a group, for example:
    /// <code>
    /// registry.Blueprints.Add(blueprint).Properties.OmitIds();
    /// </code>
    /// </summary>
    public abstract class ConstruktionRegistryBuilder
    {
        protected ConstruktionRegistryBuilder(ConstruktionRegistry registry)
        {
            Registry = registry ?? throw new ArgumentNullException(nameof(registry));
        }

        protected ConstruktionRegistry Registry { get; }

        /// <summary>
        /// Configure the blueprints added to the pipeline.
        /// </summary>
        public BlueprintsBuilder Blueprints => Registry.Blueprints;

        /// <summary>
        /// Configure how properties are constructed or omitted.
        /// </summary>
        public PropertiesBuilder Properties => Registry.Properties;

        /// <summary>
        /// Configure scalar constants such as the enumerable count.
        /// </summary>
        public ConstantsBuilder Constants => Registry.Constants;

        /// <summary>
        /// Register type substitutions and scoped instances.
        /// </summary>
        public TypesBuilder Types => Registry.Types;

        /// <summary>
        /// Alias for <see cref="Types"/>.
        /// </summary>
        public TypesBuilder Registrations => Registry.Types;

        /// <summary>
        /// Configure which constructor is used to construct objects.
        /// </summary>
        public ConstructorsBuilder Constructors => Registry.Constructors;
    }
}
