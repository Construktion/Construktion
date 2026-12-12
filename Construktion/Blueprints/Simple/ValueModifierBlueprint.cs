namespace Construktion.Blueprints.Simple
{
    using System;
    using System.Reflection;

    public class ValueModifierBlueprint<T> : AbstractExitBlueprint<T>
    {
        private readonly Func<PropertyInfo, bool> _convention;
        private readonly Func<T, T> _modifier;

        public ValueModifierBlueprint(Func<PropertyInfo, bool> convention, Func<T, T> modifier)
        {
            _convention = convention ?? throw new ArgumentNullException(nameof(convention));
            _modifier = modifier ?? throw new ArgumentNullException(nameof(modifier));
        }

        public ValueModifierBlueprint(Func<T, T> modifier)
        {
            _modifier = modifier ?? throw new ArgumentNullException(nameof(modifier));
        }

        public override bool Matches(T item, ConstruktionContext context) =>
            _convention == null || context.PropertyInfo != null && _convention(context.PropertyInfo);

        public override T Construct(T item, ConstruktionPipeline pipeline) => _modifier(item);
    }
}
