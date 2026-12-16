using System.Diagnostics.CodeAnalysis;

namespace Masasamjant.Reflection
{
    /// <summary>
    /// Represents default equality comparer of <see cref="IParameterDescriptor"/> implementation instances.
    /// </summary>
    public sealed class DefaultParameterDescriptorEqualityComparer : IParameterDescriptorEqualityComparer<IParameterDescriptor>
    {
        /// <summary>
        /// Gets instance of <see cref="DefaultParameterDescriptorEqualityComparer"/> class.
        /// </summary>
        public static DefaultParameterDescriptorEqualityComparer Instance { get; } = new DefaultParameterDescriptorEqualityComparer();

        /// <summary>
        /// Determines if two <see cref="IParameterDescriptor"/> instances are equal. 
        /// Compares all properties of <see cref="IParameterDescriptor"/> instances and default value if parameter has one.
        /// </summary>
        /// <param name="x">The first <see cref="IParameterDescriptor"/> to compare.</param>
        /// <param name="y">The second <see cref="IParameterDescriptor"/> to compare.</param>
        /// <returns><c>true</c> if the specified <see cref="IParameterDescriptor"/> instances are equal; otherwise, <c>false</c>.</returns>
        public bool Equals(IParameterDescriptor? x, IParameterDescriptor? y)
        {
            if (x == null)
                return y == null;

            if (y == null)
                return false;

            bool equals = x.ParameterName == y.ParameterName &&
                   x.ParameterType == y.ParameterType &&
                   x.IsOptionalParameter == y.IsOptionalParameter &&
                   x.HasDefaultValue == y.HasDefaultValue &&
                   x.IsOutParameter == y.IsOutParameter &&
                   x.IsInParameter == y.IsInParameter &&
                   x.IsReturnParameter == y.IsReturnParameter;

            if (equals && x.HasDefaultValue)
            {
                var defaultValueX = x.GetDefaultValue();
                var defaultValueY = y.GetDefaultValue();

                if (defaultValueX == null)
                    return defaultValueY == null;

                equals = defaultValueX.Equals(defaultValueY);
            }

            return equals;
        }

        /// <summary>
        /// Gets hash code for the specified <see cref="IParameterDescriptor"/> instance.
        /// </summary>
        /// <param name="descriptor">The <see cref="IParameterDescriptor"/> instance.</param>
        /// <returns>The hash code for the specified <see cref="IParameterDescriptor"/> instance.</returns>
        public int GetHashCode([DisallowNull] IParameterDescriptor descriptor)
        {
            var code = HashCode.Combine(descriptor.ParameterName, descriptor.ParameterType, descriptor.IsOptionalParameter,
                descriptor.HasDefaultValue, descriptor.IsOutParameter, descriptor.IsInParameter, descriptor.IsReturnParameter);

            if (descriptor.HasDefaultValue)
            {
                var defaultValue = descriptor.GetDefaultValue();

                if (defaultValue != null)
                    code = HashCode.Combine(code, defaultValue);
            }

            return code;
        }

        private DefaultParameterDescriptorEqualityComparer()
        { }
    }
}
