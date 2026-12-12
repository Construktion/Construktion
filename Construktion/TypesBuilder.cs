namespace Construktion
{
    /// <summary>
    /// Grouped configuration for type substitutions and scoped instances.
    /// Accessed through <see cref="ConstruktionRegistry.Types"/>.
    /// </summary>
    public class TypesBuilder : ConstruktionRegistryBuilder
    {
        internal TypesBuilder(ConstruktionRegistry registry) : base(registry)
        {
        }

        /// <summary>
        /// When the type is requested, construct the substitute type instead.
        /// Useful when you want to construct a specific implementation whenever an interface is requested.
        /// </summary>
        /// <typeparam name="TContract">The type to be substituted</typeparam>
        /// <typeparam name="TImplementation">Will be used for substitution</typeparam>
        public TypesBuilder Register<TContract, TImplementation>() where TImplementation : TContract
        {
            Registry.Register<TContract, TImplementation>();
            return this;
        }

        /// <summary>
        /// Register a single instance that will be supplied whenever the type is requested.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="instance"></param>
        public TypesBuilder UseInstance<T>(T instance)
        {
            Registry.UseInstance(instance);
            return this;
        }
    }
}
