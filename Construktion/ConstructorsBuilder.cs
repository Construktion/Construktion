namespace Construktion
{
    /// <summary>
    /// Grouped configuration for which constructor is used to construct objects.
    /// Accessed through <see cref="ConstruktionRegistry.Constructors"/>.
    /// </summary>
    public class ConstructorsBuilder : ConstruktionRegistryBuilder
    {
        internal ConstructorsBuilder(ConstruktionRegistry registry) : base(registry)
        {
        }

        /// <summary>
        /// Construct objects using the constructor with the fewest arguments. This is the default behavior.
        /// </summary>
        public ConstructorsBuilder UseModestCtor()
        {
            Registry.UseModestCtor();
            return this;
        }

        /// <summary>
        /// Construct objects using the constructor with the most arguments.
        /// </summary>
        public ConstructorsBuilder UseGreedyCtor()
        {
            Registry.UseGreedyCtor();
            return this;
        }

        /// <summary>
        /// Construct objects using the constructor with the fewest arguments.
        /// Alias for <see cref="UseModestCtor()"/>.
        /// </summary>
        public ConstructorsBuilder UseModest() => UseModestCtor();

        /// <summary>
        /// Construct objects using the constructor with the most arguments.
        /// Alias for <see cref="UseGreedyCtor()"/>.
        /// </summary>
        public ConstructorsBuilder UseGreedy() => UseGreedyCtor();

        /// <summary>
        /// Construct objects using the constructor with the fewest arguments.
        /// Alias for <see cref="UseModestCtor()"/>.
        /// </summary>
        public ConstructorsBuilder Modest() => UseModestCtor();

        /// <summary>
        /// Construct objects using the constructor with the most arguments.
        /// Alias for <see cref="UseGreedyCtor()"/>.
        /// </summary>
        public ConstructorsBuilder Greedy() => UseGreedyCtor();
    }
}
