namespace Construktion
{
    using System;
    using System.Reflection;

    /// <summary>
    /// Grouped configuration for how properties are constructed or omitted.
    /// Accessed through <see cref="ConstruktionRegistry.Properties"/>.
    /// </summary>
    public class PropertiesBuilder : ConstruktionRegistryBuilder
    {
        internal PropertiesBuilder(ConstruktionRegistry registry) : base(registry)
        {
        }

        /// <summary>
        /// Omit all properties of the specified type.
        /// </summary>
        /// <param name="propertyType"></param>
        public PropertiesBuilder Omit(Type propertyType)
        {
            Registry.OmitProperties(propertyType);
            return this;
        }

        /// <summary>
        /// Specify a convention to omit properties.
        /// </summary>
        /// <param name="convention"></param>
        public PropertiesBuilder Omit(Func<PropertyInfo, bool> convention)
        {
            Registry.OmitProperties(convention);
            return this;
        }

        /// <summary>
        /// Specify a convention to omit properties of the specified type.
        /// </summary>
        /// <param name="convention"></param>
        /// <param name="propertyType"></param>
        public PropertiesBuilder Omit(Func<PropertyInfo, bool> convention, Type propertyType)
        {
            Registry.OmitProperties(convention, propertyType);
            return this;
        }

        /// <summary>
        /// Specify a convention to omit properties of the specified types.
        /// </summary>
        /// <param name="convention"></param>
        /// <param name="propertyTypes"></param>
        public PropertiesBuilder Omit(Func<PropertyInfo, bool> convention, params Type[] propertyTypes)
        {
            Registry.OmitProperties(convention, propertyTypes);
            return this;
        }

        /// <summary>
        /// Omit all properties of the specified type.
        /// Alias for <see cref="Omit(Type)"/>.
        /// </summary>
        /// <param name="propertyType"></param>
        public PropertiesBuilder OmitProperties(Type propertyType) => Omit(propertyType);

        /// <summary>
        /// Specify a convention to omit properties.
        /// Alias for <see cref="Omit(Func{PropertyInfo, bool})"/>.
        /// </summary>
        /// <param name="convention"></param>
        public PropertiesBuilder OmitProperties(Func<PropertyInfo, bool> convention) => Omit(convention);

        /// <summary>
        /// Specify a convention to omit properties of the specified type.
        /// Alias for <see cref="Omit(Func{PropertyInfo, bool}, Type)"/>.
        /// </summary>
        /// <param name="convention"></param>
        /// <param name="propertyType"></param>
        public PropertiesBuilder OmitProperties(Func<PropertyInfo, bool> convention, Type propertyType)
            => Omit(convention, propertyType);

        /// <summary>
        /// Specify a convention to omit properties of the specified types.
        /// Alias for <see cref="Omit(Func{PropertyInfo, bool}, Type[])"/>.
        /// </summary>
        /// <param name="convention"></param>
        /// <param name="propertyTypes"></param>
        public PropertiesBuilder OmitProperties(Func<PropertyInfo, bool> convention, params Type[] propertyTypes)
            => Omit(convention, propertyTypes);

        /// <summary>
        /// Return 0 for ints and null for nullable ints ending in "Id".
        /// </summary>
        public PropertiesBuilder OmitIds()
        {
            Registry.OmitIds();
            return this;
        }

        /// <summary>
        /// Omit all virtual properties.
        /// </summary>
        public PropertiesBuilder OmitVirtualProperties()
        {
            Registry.OmitVirtualProperties();
            return this;
        }

        /// <summary>
        /// Omit all virtual properties.
        /// Alias for <see cref="OmitVirtualProperties()"/>.
        /// </summary>
        public PropertiesBuilder OmitVirtual() => OmitVirtualProperties();

        /// <summary>
        /// Omit properties with private setters. This is the default behavior.
        /// </summary>
        public PropertiesBuilder OmitPrivateSetters()
        {
            Registry.OmitPrivateSetters();
            return this;
        }

        /// <summary>
        /// Construct properties with private setters.
        /// </summary>
        public PropertiesBuilder ConstructPrivateSetters()
        {
            Registry.ConstructPrivateSetters();
            return this;
        }

        /// <summary>
        /// Construct properties from a supplied function matching a convention.
        /// </summary>
        /// <param name="convention"></param>
        /// <param name="value"></param>
        public PropertiesBuilder ConstructUsing(Func<PropertyInfo, bool> convention, Func<object> value)
        {
            Registry.ConstructPropertyUsing(convention, value);
            return this;
        }

        /// <summary>
        /// Construct properties from a supplied function matching a convention.
        /// Alias for <see cref="ConstructUsing(Func{PropertyInfo, bool}, Func{object})"/>.
        /// </summary>
        /// <param name="convention"></param>
        /// <param name="value"></param>
        public PropertiesBuilder ConstructPropertyUsing(Func<PropertyInfo, bool> convention, Func<object> value)
            => ConstructUsing(convention, value);
    }
}
