using System.Collections.Concurrent;

namespace Masasamjant.Reflection
{
    /// <summary>
    /// Represents object accessor to get descriptors of properties or fields of an specified object instance.
    /// </summary>
    public sealed class ObjectAccessor
    {
        private static ConcurrentDictionary<Type, ObjectAccessor> accessors = new ConcurrentDictionary<Type, ObjectAccessor>();
        private IReadOnlyCollection<IMemberDescriptor>? propertyDescriptors;
        private IReadOnlyCollection<IMemberDescriptor>? fieldDescriptors;
        private readonly Lock propertyDescriptorsLock = new Lock();
        private readonly Lock fieldDescriptorsLock = new Lock();
        private readonly bool includeNonPublic;
        private readonly Type type;

        /// <summary>
        /// Initializes new instance of the <see cref="ObjectAccessor"/> class.
        /// </summary>
        /// <remarks>If needs to cache accessors, then use the <see cref="GetAccessor"/> method.</remarks>
        /// <param name="type">The target type.</param>
        /// <param name="includeNonPublic"><c>true</c> if can access non-public members; otherwise, <c>false</c>.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="type"/> is <c>null</c>.</exception>
        public ObjectAccessor(Type type, bool includeNonPublic)
        {
            this.type = type ?? throw new ArgumentNullException(nameof(type));
            this.includeNonPublic = includeNonPublic;
        }

        /// <summary>
        /// Gets the target type of the accessor.
        /// </summary>
        public Type TargetType
        { 
            get { return type; }
        }
        
        /// <summary>
        /// Gets the cached <see cref="ObjectAccessor"/> for the specified type.
        /// </summary>
        /// <param name="type">The target type.</param>
        /// <param name="includeNonPublic"><c>true</c> if can access non-public members; otherwise, <c>false</c>.</param>
        /// <returns>The cached <see cref="ObjectAccessor"/> instance.</returns>
        /// <exception cref="ArgumentNullException">If <paramref name="type"/> is <c>null</c>.</exception>  
        public static ObjectAccessor GetAccessor(Type type, bool includeNonPublic)
        {
            ArgumentNullException.ThrowIfNull(type);
            return accessors.GetOrAdd(type, t => new ObjectAccessor(t, includeNonPublic));
        }

        /// <summary>
        /// Removes the cache accessor of specied type.
        /// </summary>
        /// <param name="type">The target type.</param>
        public static void RemoveAccessor(Type type)
        {
            ArgumentNullException.ThrowIfNull(type);
            accessors.TryRemove(type, out _);
        }

        /// <summary>
        /// Gets property descriptors of the specified instance.
        /// </summary>
        /// <param name="instance">The object instance.</param>
        /// <returns>A property descriptors.</returns>
        /// <exception cref="ArgumentNullException">If <paramref name="instance"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException">If type of <paramref name="instance"/> is not same as accessor target type.</exception>
        public IEnumerable<PropertyDescriptor> GetProperties(object instance)
        {
            CheckInstanceType(instance);
            var descriptors = GetPropertyDescriptors(instance);
            return descriptors.OfType<PropertyDescriptor>();
        }

        /// <summary>
        /// Gets field descriptors of the specified instance.
        /// </summary>
        /// <param name="instance">The object instance.</param>
        /// <returns>A field descriptors.</returns>
        /// <exception cref="ArgumentNullException">If <paramref name="instance"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException">If type of <paramref name="instance"/> is not same as accessor target type.</exception>
        public IEnumerable<FieldDescriptor> GetFields(object instance)
        {
            CheckInstanceType(instance);
            var descriptors = GetFieldDescriptors(instance);
            return descriptors.OfType<FieldDescriptor>();
        }

        private void CheckInstanceType(object instance)
        {
            ArgumentNullException.ThrowIfNull(instance);

            if (!type.Equals(instance.GetType()))
                throw new ArgumentException($"The instance type '{instance.GetType()}' does not match the accessor type '{type}'.", nameof(instance));
        }

        private IReadOnlyCollection<IMemberDescriptor> GetPropertyDescriptors(object instance)
        {
            if (propertyDescriptors == null)
            {
                lock (propertyDescriptorsLock)
                {
                    if (propertyDescriptors == null)
                    {
                        propertyDescriptors = GetMemberDescriptors(instance, includeNonPublic, false, true);
                    }
                }
            }

            return propertyDescriptors;
        }

        private IReadOnlyCollection<IMemberDescriptor> GetFieldDescriptors(object instance)
        {
            if (fieldDescriptors == null)
            {
                lock (fieldDescriptorsLock)
                {
                    if (fieldDescriptors == null)
                    {
                        fieldDescriptors = GetMemberDescriptors(instance, includeNonPublic, true, false);
                    }
                }
            }

            return fieldDescriptors;
        }

        private static IReadOnlyCollection<IMemberDescriptor> GetMemberDescriptors(object instance, bool includeNonPublic, bool visitFields, bool visitProperties)
        {
            var visitor = new ObjectVisitor(instance)
            {
                VisitNonPublicMembers = includeNonPublic,
                IsFieldsVisited = visitFields,
                IsPropertiesVisited = visitProperties
            };

            return visitor.Visit();
        }
    }
}
