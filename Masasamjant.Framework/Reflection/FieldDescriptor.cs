using System.Reflection;

namespace Masasamjant.Reflection
{
    /// <summary>
    /// Represents descriptor of a field.
    /// </summary>
    public sealed class FieldDescriptor : MemberDescriptor<FieldInfo>
    {
        private readonly FieldInfo field;

        /// <summary>
        /// Initializes new instance of the <see cref="FieldDescriptor"/> class.
        /// </summary>
        /// <param name="field">The field info.</param>
        /// <param name="targetType">The target type containing the field.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="field"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException">If the field does not belong to the target type.</exception>
        public FieldDescriptor(FieldInfo field, Type targetType)
            : base(targetType)
        {
            ArgumentNullException.ThrowIfNull(field);

            if (field.DeclaringType != null && !field.DeclaringType.Equals(targetType))
                throw new ArgumentException($"The field '{field.Name}' does not belong to the target type '{targetType.FullName}'.", nameof(field));

            this.field = field;
            IsInstanceMember = !field.IsStatic;
        }

        /// <summary>
        /// Gets the field type
        /// </summary>
        public override Type MemberType => this.field.FieldType;

        /// <summary>
        /// Gets the field info.
        /// </summary>
        public override FieldInfo Member => this.field;

        /// <summary>
        /// Gets if can read field value.
        /// </summary>
        public override bool CanRead => true;

        /// <summary>
        /// Gets if can set field value.
        /// </summary>
        public override bool CanWrite => !this.field.IsInitOnly;

        /// <summary>
        /// Gets what kind of member is described.
        /// </summary>
        /// <remarks><see cref="MemberKind.Field"/> always.</remarks>
        public override MemberKind MemberKind => MemberKind.Field;
    }
}
