using System.Reflection;

namespace Masasamjant.Reflection
{
    /// <summary>
    /// Represents descriptor of a constructor.
    /// </summary>
    public sealed class ConstructorDescriptor : MemberDescriptor<ConstructorInfo>
    {
        private readonly ConstructorInfo constructor;

        /// <summary>
        /// Initializes new instance of the <see cref="ConstructorDescriptor"/> class.
        /// </summary>
        /// <param name="constructor">The constructor info.</param>
        /// <param name="targetType">The target type.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="constructor"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException">If <paramref name="constructor"/> does not belong to the <paramref name="targetType"/>.</exception>
        public ConstructorDescriptor(ConstructorInfo constructor, Type targetType)
            : base(targetType)
        {
            ArgumentNullException.ThrowIfNull(constructor);

            if (constructor.DeclaringType != null && !constructor.DeclaringType.Equals(targetType))
                throw new ArgumentException($"The constructor '{constructor}' does not belong to the target type '{targetType.FullName}'.", nameof(constructor  ));

            this.constructor = constructor;
            IsInstanceMember = !constructor.IsStatic;
        }

        /// <summary>
        /// Gets the declaring type of the constructor.
        /// </summary>
        public override Type MemberType => constructor.DeclaringType ?? TargetType;

        /// <summary>
        /// Gets the constructor info.
        /// </summary>
        public override ConstructorInfo Member => constructor;

        /// <summary>
        /// Gets if constructor can be read. Returns <c>true</c> always.
        /// </summary>
        public override bool CanRead => true;

        /// <summary>
        /// Gets if constructor can be write. Returns <c>true</c> always.
        /// </summary>
        public override bool CanWrite => true;

        /// <summary>
        /// Gets the member kind.
        /// </summary>
        public override MemberKind MemberKind => MemberKind.Constructor;

        /// <summary>
        /// Gets parameters of the constructor.
        /// </summary>
        /// <returns>A parameters of the constructor.</returns>
        public override IReadOnlyCollection<IParameterDescriptor> GetParameters()
        {
            var parameters = constructor.GetParameters();

            if (parameters.Length == 0)
                return new List<IParameterDescriptor>().AsReadOnly();

            var parameterList = new List<IParameterDescriptor>(parameters.Length);
            parameterList.AddRange(parameters.Select(parameter => new ParameterDescriptor(parameter)));
            return parameterList.AsReadOnly();
        }
    }
}
