using System.Reflection;

namespace Masasamjant.Reflection
{
    /// <summary>
    /// Represents abstract member visitor.
    /// </summary>
    public abstract class MemberVisitor : IMemberVisitor
    {
        /// <summary>
        /// Gets or sets if non-public members are visited. 
        /// Default value is <c>false</c>.
        /// </summary>
        public bool VisitNonPublicMembers { get; set; } = false;

        /// <summary>
        /// Gets or sets if fields are visited. 
        /// Default value is <c>false</c>.
        /// </summary>
        public bool IsFieldsVisited { get; set; } = false;

        /// <summary>
        /// Gets or sets if properties are visited. 
        /// Default value is <c>true</c>.
        /// </summary>
        public bool IsPropertiesVisited { get; set; } = true;

        /// <summary>
        /// Gets or sets if methods are visited. 
        /// Default value is <c>false</c>.
        /// </summary>
        public bool IsMethodsVisited { get; set; } = false;

        /// <summary>
        /// Gets or sets if constructors are visited. 
        /// Default value is <c>false</c>.
        /// </summary>
        public bool IsConstructorsVisited { get; set; } = false;

        /// <summary>
        /// Visits specified members.
        /// </summary>
        /// <returns>A descriptors of visited members.</returns>
        public abstract IReadOnlyCollection<IMemberDescriptor> Visit();

        /// <summary>
        /// Visit members of specified type and instance. 
        /// Descriptors are appended to result collection in following order: fields, properties, methods, constructors.
        /// </summary>
        /// <param name="type">The visited type.</param>
        /// <param name="instance">The visited instance, or <c>null</c> for static members.</param>
        /// <returns>A descriptors of visited members.</returns>
        protected IReadOnlyCollection<IMemberDescriptor> Visit(Type type, bool instance)
        {
            var members = new List<IMemberDescriptor>();

            var bindingFlags = GetBindingFlags(instance, VisitNonPublicMembers);

            if (IsFieldsVisited)
                VisitFields(type, instance, bindingFlags, members);

            if (IsPropertiesVisited)
                VisitProperties(type, instance, bindingFlags, members);

            if (IsMethodsVisited)
                VisitMethods(type, instance, bindingFlags, members);

            if (IsConstructorsVisited)
                VisitConstructors(type, instance, bindingFlags, members);

            return members.AsReadOnly();
        }

        private static void VisitProperties(Type type, bool instance, BindingFlags bindingFlags, List<IMemberDescriptor> members)
        {
            var properties = type.GetProperties(bindingFlags);

            foreach (var property in properties)
                members.Add(new PropertyDescriptor(property, type));
        }

        private static void VisitFields(Type type, bool instance, BindingFlags bindingFlags, List<IMemberDescriptor> members)
        {
            var fields = type.GetFields(bindingFlags);
            
            foreach (var field in fields)
                members.Add(new FieldDescriptor(field, type));
        }

        private static void VisitMethods(Type type, bool instance, BindingFlags bindingFlags, List<IMemberDescriptor> members)
        {
            bindingFlags |= BindingFlags.InvokeMethod;
            var methods = type.GetMethods(bindingFlags);
            foreach (var method in methods)
                members.Add(new MethodDescriptor(method, type));
        }

        private static void VisitConstructors(Type type, bool instance, BindingFlags bindingFlags, List<IMemberDescriptor> members)
        {
            bindingFlags |= BindingFlags.CreateInstance;
            var constructors = type.GetConstructors(bindingFlags);
            foreach (var constructor in constructors)
                members.Add(new ConstructorDescriptor(constructor, type));
        }

        private static BindingFlags GetBindingFlags(bool instance, bool nonPublic)
        {
            BindingFlags bindingFlags = BindingFlags.Public;

            if (instance)
                bindingFlags |= BindingFlags.Instance;
            else
                bindingFlags |= BindingFlags.Static;

            if (nonPublic)
                bindingFlags |= BindingFlags.NonPublic;

            return bindingFlags;
        }
    }
}
