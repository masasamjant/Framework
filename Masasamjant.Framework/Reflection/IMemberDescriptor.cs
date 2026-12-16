using System.Reflection;

namespace Masasamjant.Reflection
{
    /// <summary>
    /// Represents member descriptor.
    /// </summary>
    public interface IMemberDescriptor
    {
        /// <summary>
        /// Gets the target type.
        /// </summary>
        Type TargetType { get; }

        /// <summary>
        /// Gets if this represents instance member or not.
        /// </summary>
        /// <remarks>If <c>true</c>, this represents an instance member; otherwise, it represents a static member.</remarks>
        bool IsInstanceMember { get; }

        /// <summary>
        /// Gets the member info.
        /// </summary>
        MemberInfo Member { get; }

        /// <summary>
        /// Gets the member type.
        /// </summary>
        Type MemberType { get; }

        /// <summary>
        /// Gets the member name.
        /// </summary>
        string MemberName { get; }

        /// <summary>
        /// Gets if can read member value.
        /// </summary>
        bool CanRead { get; }

        /// <summary>
        /// Gets if can write member value.
        /// </summary>
        bool CanWrite { get; }

        /// <summary>
        /// Gets what kind of member is described.
        /// </summary>
        MemberKind MemberKind { get; }

        /// <summary>
        /// Gets the parameters of the member.
        /// </summary>
        /// <returns>A parameters of the member.</returns>
        /// <exception cref="NotSupportedException">If member does not support parameters like fields.</exception>
        IReadOnlyCollection<IParameterDescriptor> GetParameters();
    }
}
