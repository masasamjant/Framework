namespace Masasamjant.Plugins.Runtime
{
    /// <summary>
    /// Represents provider of <see cref="IPluginConfiguration"/> for a plugin specified by <see cref="PluginInfo"/>.
    /// </summary>
    public interface IPluginConfigurationProvider
    {
        /// <summary>
        /// Gets <see cref="IPluginConfiguration"/> for the plugin specified by <see cref="PluginInfo"/>.
        /// </summary>
        /// <param name="pluginInfo">The plugin information.</param>
        /// <returns>A plugin configuration or <c>null</c>, if plugin does not need configuration parameters.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="pluginInfo"/> is <c>null</c>.</exception>
        IPluginConfiguration? GetPluginConfiguration(PluginInfo pluginInfo);
    }
}
