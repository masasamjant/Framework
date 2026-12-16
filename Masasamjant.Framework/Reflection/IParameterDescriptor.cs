namespace Masasamjant.Reflection
{
    /// <summary>
    /// Represents descriptor of parameter.
    /// </summary>
    public interface IParameterDescriptor
    {
        /// <summary>
        /// Gets the parameter name or <c>null</c>, if parameter does not have a name like when is return parameter.
        /// </summary>
        string? ParameterName { get; }

        /// <summary>
        /// Gets the parameter type.
        /// </summary>
        Type ParameterType { get; }

        /// <summary>
        /// Gets if or not parameter is optional.
        /// </summary>
        bool IsOptionalParameter { get; }

        /// <summary>
        /// Gets if or not parameter has default value.
        /// </summary>
        bool HasDefaultValue { get; }

        /// <summary>
        /// Gets if or not parameter is [out] parameter.
        /// </summary>
        bool IsOutParameter { get; }

        /// <summary>
        /// Gets if or not parameter is [in] parameter.
        /// </summary>
        bool IsInParameter { get; }

        /// <summary>
        /// Gets if or not parameter is return value.
        /// </summary>
        bool IsReturnParameter { get; }

        /// <summary>
        /// Gets the default value if parameter has one.
        /// </summary>
        /// <returns>A parameter default value.</returns>
        /// <exception cref="InvalidOperationException">If parameter does not have a default value.</exception>
        object? GetDefaultValue();
    }
}
