using System.Reflection;

namespace Masasamjant.Reflection
{
    /// <summary>
    /// Represents descriptor of parameter.
    /// </summary>
    public sealed class ParameterDescriptor : IParameterDescriptor
    {
        private readonly ParameterInfo parameter;

        /// <summary>
        /// Initializes new instance of the <see cref="ParameterDescriptor"/> class.
        /// </summary>
        /// <param name="parameter">The parameter info.</param>
        /// <param name="isReturnParameter">Indicates if the parameter is a return parameter.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="parameter"/> is <c>null</c>.</exception>
        public ParameterDescriptor(ParameterInfo parameter, bool isReturnParameter = false)
        {
            this.parameter = parameter ?? throw new ArgumentNullException(nameof(parameter));
            IsReturnParameter = isReturnParameter;
        }

        /// <summary>
        /// Gets the parameter name or <c>null</c>, if parameter does not have a name like when is return parameter.
        /// </summary>
        public string? ParameterName => parameter.Name;

        /// <summary>
        /// Gets the parameter type.
        /// </summary>
        public Type ParameterType => parameter.ParameterType;

        /// <summary>
        /// Gets if or not parameter is optional.
        /// </summary>
        public bool IsOptionalParameter => parameter.IsOptional;

        /// <summary>
        /// Gets if or not parameter has default value.
        /// </summary>
        public bool HasDefaultValue => parameter.HasDefaultValue;

        /// <summary>
        /// Gets if or not parameter is [out] parameter.
        /// </summary>
        public bool IsOutParameter => parameter.IsOut;

        /// <summary>
        /// Gets if or not parameter is [in] parameter.
        /// </summary>
        public bool IsInParameter => parameter.IsIn;

        /// <summary>
        /// Gets if or not parameter is return value.
        /// </summary>
        public bool IsReturnParameter { get; }

        /// <summary>
        /// Gets the default value if parameter has one.
        /// </summary>
        /// <returns>A parameter default value.</returns>
        /// <exception cref="InvalidOperationException">If parameter does not have a default value.</exception>
        public object? GetDefaultValue()
        {
            if (!HasDefaultValue)
                throw new InvalidOperationException("Parameter does not have a default value.");

            return parameter.DefaultValue;
        }
    }
}
