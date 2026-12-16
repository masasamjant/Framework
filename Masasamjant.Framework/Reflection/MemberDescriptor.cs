using System.Reflection;

namespace Masasamjant.Reflection
{
    /// <summary>
    /// Represents abstract member descriptor.   
    /// </summary>
    public abstract class MemberDescriptor<TMember> : IMemberDescriptor
        where TMember : MemberInfo
    {
        /// <summary>
        /// Initializes new instance of the <see cref="MemberDescriptor"/> class.
        /// </summary>
        /// <param name="targetType">The target type containing the member.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="targetType"/> is <c>null</c>.</exception>
        protected MemberDescriptor(Type targetType)
        {
            TargetType = targetType ?? throw new ArgumentNullException(nameof(targetType));
        }

        /// <summary>
        /// Gets the target type containing the member.
        /// </summary>
        public Type TargetType { get; }

        /// <summary>
        /// Gets whether or not represents instance member.
        /// </summary>
        public bool IsInstanceMember { get; protected set; }

        /// <summary>
        /// Gets the member type.
        /// </summary>
        public abstract Type MemberType { get; }

        /// <summary>
        /// Gets the member info.
        /// </summary>
        public abstract TMember Member { get; }

        /// <summary>
        /// Gets the member name.
        /// </summary>
        public string MemberName
        {
            get { return Member.Name; }
        }

        /// <summary>
        /// Gets if can read member value.
        /// </summary>
        public abstract bool CanRead { get; }

        /// <summary>
        /// Gets if can write member value.
        /// </summary>
        public abstract bool CanWrite { get; }

        /// <summary>
        /// Gets what kind of member is described.
        /// </summary>
        public abstract MemberKind MemberKind { get; }

        /// <summary>
        /// Check if object instance is <see cref="MemberDescriptor"/> and equal with this instance.
        /// </summary>
        /// <param name="obj">The object to compare with the current instance.</param>
        /// <returns><c>true</c> if the specified object is equal to the current instance; otherwise, <c>false</c>.</returns>
        public override bool Equals(object? obj)
        {
            if (obj is MemberDescriptor<TMember> other)
            {
                return IsInstanceMember == other.IsInstanceMember &&
                    TargetType.Equals(other.TargetType) &&
                    MemberKind == other.MemberKind &&
                    Member.Equals(other.Member);
            }

            return false;
        }

        /// <summary>
        /// Gets hash code.
        /// </summary>
        /// <returns>A hash code.</returns>
        public override int GetHashCode()
        {
            int code = HashCode.Combine(MemberKind, Member, TargetType);
            code ^= IsInstanceMember ? 2 : 4;
            return code;
        }

        /// <summary>
        /// Gets the parameters of the member.
        /// </summary>
        /// <returns>A parameters of the member.</returns>
        /// <exception cref="NotSupportedException">If member does not support parameters like fields.</exception>
        public virtual IReadOnlyCollection<IParameterDescriptor> GetParameters()
        {
            throw new NotSupportedException("Getting parameters of this member is not supported.");
        }

        MemberInfo IMemberDescriptor.Member => Member;
    }
}
