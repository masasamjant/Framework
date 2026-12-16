using System.Reflection;

namespace Masasamjant.Reflection
{
    /// <summary>
    /// Represents descriptor of a method.
    /// </summary>
    public sealed class MethodDescriptor : MemberDescriptor<MethodInfo>
    {
        private readonly MethodInfo method;

        /// <summary>
        /// Initializes new instance of the <see cref="MethodDescriptor"/> class.
        /// </summary>
        /// <param name="method">The method info.</param>
        /// <param name="targetType">The target type.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="method"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException">If the method does not belong to the target type.</exception>
        public MethodDescriptor(MethodInfo method, Type targetType)
            : base(targetType)
        {
            ArgumentNullException.ThrowIfNull(method);
            
            if (method.DeclaringType != null && !method.DeclaringType.Equals(targetType))
                throw new ArgumentException($"The method '{method.Name}' does not belong to the target type '{targetType.FullName}'.", nameof(method));
            
            this.method = method;
            IsInstanceMember = !method.IsStatic;
        }

        /// <summary>
        /// Gets the return type of the method.
        /// </summary>
        public override Type MemberType => method.ReturnType;

        /// <summary>
        /// Gets the method info.
        /// </summary>
        public override MethodInfo Member => method;

        /// <summary>
        /// Gets if method can be read. Returns <c>true</c> always.
        /// </summary>
        public override bool CanRead => true;

        /// <summary>
        /// Gets if method can be write. Returns <c>true</c> always.
        /// </summary>
        public override bool CanWrite => true;

        /// <summary>
        /// Gets the member kind.
        /// </summary>
        public override MemberKind MemberKind => MemberKind.Method;

        /// <summary>
        /// Gets the parameters of the method. 
        /// First parameter is always the return parameter.
        /// </summary>
        /// <returns>A collection of method parameters.</returns>
        public override IReadOnlyCollection<IParameterDescriptor> GetParameters()
        {
            var parameters = method.GetParameters();

            var parameterDescriptors = new List<IParameterDescriptor>(parameters.Length + 1)
            {
                new ParameterDescriptor(method.ReturnParameter, true)
            };

            foreach (var parameter in parameters)
                parameterDescriptors.Add(new ParameterDescriptor(parameter));

            return parameterDescriptors.AsReadOnly();
        }
    }
}
