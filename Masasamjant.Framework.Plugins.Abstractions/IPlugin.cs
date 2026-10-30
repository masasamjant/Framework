using System;

namespace Masasamjant.Plugins
{
    /// <summary>
    /// Represents plugin. The plugin implementation must have a public parameterless constructor
    /// to create instance. If plugin requires some configuration before it executed, use <see cref="Configure(IPluginConfiguration)"/> method.
    /// Execution time input and output must be provided by <see cref="Execute(IPluginRequest)"/> method. 
    /// All exceptions should be handled and informed in response from <see cref="Execute(IPluginRequest)"/> method. 
    /// The user of plugin must invoke at least once <see cref="Configure(IPluginConfiguration)"/> method before <see cref="Execute(IPluginRequest)"/> method, but 
    /// after configuration <see cref="Execute(IPluginRequest)"/> can be invoked multiple times after configuration. Reconfiguration should not be possible between executions. 
    /// If plugin is disposable, it should implement <see cref="IDisposable"/> interface and release all resources in <see cref="IDisposable.Dispose()"/> method.
    /// </summary>
    public interface IPlugin
    {
        /// <summary>
        /// Gets the plugin name.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets the plugin description.
        /// </summary>
        string Description { get; }

        /// <summary>
        /// Provides way to configure plugin instance before it is executed.
        /// If configuration is not needed, then this method should return immediately. 
        /// If exception occurs in configuration, it should be not thrown but informed in response when plugin is executed.
        /// </summary>
        /// <param name="configuration">The plugin configuration.</param>
        /// <exception cref="InvalidOperationException">If exception occurs that plugin cannot handle or report in execution.</exception>
        void Configure(IPluginConfiguration configuration);

        /// <summary>
        /// Executes plugin with specified request.
        /// </summary>
        /// <param name="request">The plugin request.</param>
        /// <returns>A plugin response.</returns>
        /// <exception cref="InvalidOperationException">If exception occurs that plugin cannot handle or report in execution.</exception>
        IPluginResponse Execute(IPluginRequest request);
    }
}
