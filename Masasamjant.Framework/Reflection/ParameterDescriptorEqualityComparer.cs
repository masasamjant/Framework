using System.Diagnostics.CodeAnalysis;

namespace Masasamjant.Reflection
{
    /// <summary>
    /// Represents equality comparer of <see cref="ParameterDescriptor"/> instances.
    /// </summary>
    public class ParameterDescriptorEqualityComparer : IParameterDescriptorEqualityComparer<ParameterDescriptor>
    {
        /// <summary>
        /// Determines if two <see cref="ParameterDescriptor"/> instances are equal. 
        /// Default implementation compares all properties of <see cref="ParameterDescriptor"/> instances and default value if parameter has one.
        /// </summary>
        /// <remarks>When override, then also override <see cref="GetHashCode(ParameterDescriptor)"/> to match equality comparison to ensure that equal instances have same hash code.</remarks>
        /// <param name="x">The first <see cref="ParameterDescriptor"/> to compare.</param>
        /// <param name="y">The second <see cref="ParameterDescriptor"/> to compare.</param>
        /// <returns><c>true</c> if the specified <see cref="ParameterDescriptor"/> instances are equal; otherwise, <c>false</c>.</returns>
        public virtual bool Equals(ParameterDescriptor? x, ParameterDescriptor? y)
        {
            return DefaultParameterDescriptorEqualityComparer.Instance.Equals(x, y);
        }

        /// <summary>
        /// Gets hash code for the specified <see cref="ParameterDescriptor"/> instance.
        /// </summary>
        /// <remarks>
        /// If derived classes override <see cref="Equals(ParameterDescriptor?, ParameterDescriptor?)"/>, 
        /// they must also override this method to match equality comparison to ensure that equal instances have same hash code.
        /// </remarks>
        /// <param name="descriptor">The <see cref="ParameterDescriptor"/> instance.</param>
        /// <returns>The hash code for the specified <see cref="ParameterDescriptor"/> instance.</returns>
        public virtual int GetHashCode([DisallowNull] ParameterDescriptor descriptor)
        {
            return DefaultParameterDescriptorEqualityComparer.Instance.GetHashCode(descriptor);
        }
    }
}
