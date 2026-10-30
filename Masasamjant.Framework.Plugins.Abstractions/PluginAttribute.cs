using System;
using System.Linq;

namespace Masasamjant.Plugins
{
    /// <summary>
    /// Attribute to define plugin type in assembly.
    /// </summary>
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true, Inherited = false)]
    public sealed class PluginAttribute : Attribute
    {
        /// <summary>
        /// Initializes new instance of the <see cref="PluginAttribute"/> class.
        /// </summary>
        /// <param name="pluginType">The plugin type.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="pluginType"/> is <c>null</c>.</exception>
        /// <exception cref="ArgumentException">If <paramref name="pluginType"/> does not implement <see cref="IPlugin"/> interface.</exception>
        public PluginAttribute(Type pluginType)
        {
            if (pluginType == null)
                throw new ArgumentNullException(nameof(pluginType));

            string pluginTypeName = typeof(IPlugin).AssemblyQualifiedName;

            if (!pluginType.GetInterfaces().Any(type => string.Equals(type.AssemblyQualifiedName, pluginTypeName)))
                throw new ArgumentException($"Type {pluginType.FullName} does not implement {nameof(IPlugin)} interface.", nameof(pluginType));

            PluginType = pluginType;
        }

        /// <summary>
        /// Gets the plugin type.
        /// </summary>
        public Type PluginType { get; }
    }
}
