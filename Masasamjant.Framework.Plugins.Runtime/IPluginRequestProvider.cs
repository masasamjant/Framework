namespace Masasamjant.Plugins.Runtime
{
    /// <summary>
    /// Represents provider of <see cref="IPluginRequest"/> for a plugin specified by <see cref="PluginInfo"/>.
    /// </summary>
    public interface IPluginRequestProvider
    {
        /// <summary>
        /// Gets <see cref="IPluginRequest"/> for the plugin specified by <see cref="PluginInfo"/>.
        /// </summary>
        /// <param name="pluginInfo">The plugin information.</param>
        /// <returns>A plugin request.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="pluginInfo"/> is <c>null</c>.</exception>
        IPluginRequest? GetPluginRequest(PluginInfo pluginInfo);
    }
}
