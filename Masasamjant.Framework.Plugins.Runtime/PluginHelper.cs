using Masasamjant.Reflection;

namespace Masasamjant.Plugins.Runtime
{
    /// <summary>
    /// Provides helper methods for runtime plugins.
    /// </summary>
    public static class PluginHelper
    {
        /// <summary>
        /// Gets plugins in assembly specified by path.
        /// </summary>
        /// <param name="assemblyPath">The path to assembly file.</param>
        /// <returns>A read-only collection of plugin information.</returns>
        /// <exception cref="ArgumentNullException">If <paramref name="assemblyPath"/> is <c>null</c>, empty, or consists only of white-space characters.</exception>
        /// <exception cref="FileNotFoundException">If the assembly file specified by <paramref name="assemblyPath"/> does not exist.</exception>
        public static IReadOnlyCollection<PluginInfo> GetAssemblyPlugins(string assemblyPath)
        {
            var pluginAttributeName = typeof(PluginAttribute).AssemblyQualifiedName;

            using (var inspector = new AssemblyAttributeInspector(assemblyPath))
            { 
                var attributes = inspector.GetCustomAttributes();
                var plugins = new List<PluginInfo>(attributes.Count);

                foreach (var attribute in attributes)
                {
                    if (string.Equals(attribute.AttributeType.AssemblyQualifiedName, pluginAttributeName, StringComparison.OrdinalIgnoreCase))
                    {
                        var pluginType = attribute.ConstructorArguments[0].Value as Type;

                        if (pluginType != null)
                            plugins.Add(new PluginInfo(assemblyPath, pluginType.FullName!));
                    }
                }

                return plugins;
            }
        }
    }
}
