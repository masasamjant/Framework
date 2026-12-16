namespace Masasamjant.Reflection
{
    /// <summary>
    /// Represents member visitor to visit static members of specified type.
    /// </summary>
    public sealed class TypeVisitor : MemberVisitor
    {
        private readonly Type type;

        /// <summary>
        /// Initializes new instance of the <see cref="TypeVisitor"/> class.
        /// </summary>
        /// <param name="type">The type whose static members are to be visited.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="type"/> is <c>null</c>.</exception>
        public TypeVisitor(Type type)
        {
            this.type = type ?? throw new ArgumentNullException(nameof(type));
        }

        /// <summary>
        /// Visits specified members.
        /// </summary>
        /// <returns>A descriptors of visited members.</returns>
        public override IReadOnlyCollection<IMemberDescriptor> Visit()
        {
            return Visit(type, false);
        }
    }
}
