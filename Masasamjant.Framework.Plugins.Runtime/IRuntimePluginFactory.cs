namespace Masasamjant.Plugins.Runtime
{
    /// <summary>
    /// Represents factory to create instance of <see cref="IRuntimePlugin"/> implementation.
    /// </summary>
    public interface IRuntimePluginFactory
    {
        /// <summary>
        /// Creates an instance of <see cref="IRuntimePlugin"/> implementation.
        /// </summary>
        /// <param name="info">The plugin information.</param>
        /// <returns>An instance of <see cref="IRuntimePlugin"/> implementation.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="info"/> is <c>null</c>.</exception>
        IRuntimePlugin CreatePlugin(PluginInfo info);
    }
}
