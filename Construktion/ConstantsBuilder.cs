namespace Construktion
{
    /// <summary>
    /// Grouped configuration for scalar constants.
    /// Accessed through <see cref="ConstruktionRegistry.Constants"/>.
    /// </summary>
    public class ConstantsBuilder : ConstruktionRegistryBuilder
    {
        internal ConstantsBuilder(ConstruktionRegistry registry) : base(registry)
        {
        }

        /// <summary>
        /// Configure how many items to be returned in an IEnumerable. The default is 3.
        /// </summary>
        /// <param name="count"></param>
        /// <exception cref="System.ArgumentException">Throws argument exception when count is less than 0</exception>
        public ConstantsBuilder EnumerableCount(int count)
        {
            Registry.EnumerableCount(count);
            return this;
        }

        /// <summary>
        /// Configure how many levels of recursion to construct. By default recursive properties are ignored.
        /// </summary>
        /// <param name="limit"></param>
        /// <exception cref="System.ArgumentException">Throws argument exception when limit is less than 0</exception>
        public ConstantsBuilder RecursionLimit(int limit)
        {
            Registry.RecursionLimit(limit);
            return this;
        }

        /// <summary>
        /// Configure whether an exception should be thrown when recursive properties are detected. By default it won't throw.
        /// </summary>
        /// <param name="shouldThrow"></param>
        public ConstantsBuilder ThrowOnRecursion(bool shouldThrow)
        {
            Registry.ThrowOnRecursion(shouldThrow);
            return this;
        }

        /// <summary>
        /// Configure whether an exception should be thrown when recursive properties are detected.
        /// Alias for <see cref="ThrowOnRecursion(bool)"/> with <c>true</c>.
        /// </summary>
        public ConstantsBuilder ThrowOnRecursion() => ThrowOnRecursion(true);

        /// <summary>
        /// Set how many levels of nested properties should be created. When set to 1 for example, only top level properties will be constructed.
        /// </summary>
        /// <param name="maxDepth"></param>
        public ConstantsBuilder MaxDepth(int maxDepth)
        {
            Registry.MaxDepth(maxDepth);
            return this;
        }
    }
}
