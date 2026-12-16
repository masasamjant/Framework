namespace Masasamjant.Reflection
{
    /// <summary>
    /// Represents equality comparer of <typeparamref name="TParameterDescriptor"/> instances.
    /// </summary>
    /// <typeparam name="TParameterDescriptor">The type of the parameter descriptor.</typeparam>
    public interface IParameterDescriptorEqualityComparer<TParameterDescriptor> : IEqualityComparer<TParameterDescriptor>
        where TParameterDescriptor : IParameterDescriptor
    { }
}
