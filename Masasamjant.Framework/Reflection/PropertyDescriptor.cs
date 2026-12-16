using System.Reflection;

namespace Masasamjant.Reflection
{
    /// <summary>
    /// Represents descriptor of a property.
    /// </summary>
    public sealed class PropertyDescriptor : MemberDescriptor<PropertyInfo>
    {
        private readonly PropertyInfo property;
        
        /// <summary>
        /// Initializes new instance of the <see cref="PropertyDescriptor"/> class.
        /// </summary>
        /// <param name="property">The property info.</param>
        /// <param name="targetType">The target type containing the property.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="property"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException">If the property does not belong to the target type.</exception>
        public PropertyDescriptor(PropertyInfo property, Type targetType) 
            : base(targetType)
        {
            ArgumentNullException.ThrowIfNull(property);
            
            if (property.DeclaringType != null && !property.DeclaringType.Equals(targetType))
                throw new ArgumentException($"The property '{property.Name}' does not belong to the target type '{targetType.FullName}'.", nameof(property));

            this.property = property;
            IsInstanceMember = !property.IsStatic();
        }
        
        /// <summary>
        /// Gets the property type.
        /// </summary>
        public override Type MemberType => property.PropertyType;

        /// <summary>
        /// Gets the property info.
        /// </summary>
        public override PropertyInfo Member => property;
        
        /// <summary>
        /// Gets if can get property value.
        /// </summary>
        public override bool CanRead => property.CanRead;

        /// <summary>
        /// Gets if can set property value.
        /// </summary>
        public override bool CanWrite => property.CanWrite;

        /// <summary>
        /// Gets what kind of member is described.
        /// </summary>
        /// <remarks><see cref="MemberKind.Property"/> always.</remarks>
        public override MemberKind MemberKind => MemberKind.Property;

        /// <summary>
        /// Gets the index parameters if represents indexer property; otherwise empty collection.
        /// </summary>
        /// <returns>A parameters of property.</returns>
        public override IReadOnlyCollection<IParameterDescriptor> GetParameters()
        { 
            var parameters = property.GetIndexParameters();

            if (parameters == null || parameters.Length == 0)
                return new List<IParameterDescriptor>(0).AsReadOnly();

            var parameterList = new List<IParameterDescriptor>(parameters.Length);
            parameterList.AddRange(parameters.Select(parameter => new ParameterDescriptor(parameter)));
            return parameterList.AsReadOnly();
        }
    }
}
