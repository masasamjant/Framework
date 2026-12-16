namespace Masasamjant.Reflection
{
    /// <summary>
    /// Represents member visitor to visit instance members of specified object.
    /// </summary>
    public sealed class ObjectVisitor : MemberVisitor
    {
        private readonly object instance;

        /// <summary>
        /// Initializes new instance of the <see cref="ObjectVisitor"/> class.
        /// </summary>
        /// <param name="instance">The instance whose members are to be visited.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="instance"/> is <c>null</c>.</exception>
        public ObjectVisitor(object instance)
        {
            this.instance = instance ?? throw new ArgumentNullException(nameof(instance));
        }

        /// <summary>
        /// Visits specified members.
        /// </summary>
        /// <returns>A descriptors of visited members.</returns>
        public override IReadOnlyCollection<IMemberDescriptor> Visit()
        { 
            return Visit(instance.GetType(), true);
        }
    }
}
