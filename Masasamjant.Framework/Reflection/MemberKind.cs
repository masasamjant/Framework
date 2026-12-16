namespace Masasamjant.Reflection
{
    /// <summary>
    /// Defines kinds of member.
    /// </summary>
    public enum MemberKind : int
    {
        /// <summary>
        /// Member is property.
        /// </summary>
        Property = 0,

        /// <summary>
        /// Member is field.
        /// </summary>
        Field = 1,

        /// <summary>
        /// Member is method.
        /// </summary>
        Method = 2,

        /// <summary>
        /// Member is constructor.
        /// </summary>
        Constructor = 3,

        /// <summary>
        /// Member is event.
        /// </summary>
        Event = 4
    }
}
