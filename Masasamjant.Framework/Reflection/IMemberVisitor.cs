namespace Masasamjant.Reflection
{
    /// <summary>
    /// Represents member visitor.
    /// </summary>
    public interface IMemberVisitor
    {
        /// <summary>
        /// Gets or sets if non-public members are visited. 
        /// </summary>
        bool VisitNonPublicMembers { get; set; }

        /// <summary>
        /// Gets or sets if fields are visited. 
        /// </summary>
        bool IsFieldsVisited { get; set; }

        /// <summary>
        /// Gets or sets if properties are visited. 
        /// </summary>
        bool IsPropertiesVisited { get; set; }

        /// <summary>
        /// Gets or sets if methods are visited.
        /// </summary>
        bool IsMethodsVisited { get; set; }

        /// <summary>
        /// Gets or sets if constructors are visited.
        /// </summary>
        bool IsConstructorsVisited { get; set; }

        /// <summary>
        /// Visits specified members.
        /// </summary>
        /// <returns>A descriptors of visited members.</returns>
        IReadOnlyCollection<IMemberDescriptor> Visit();
    }
}
