namespace Masasamjant.Plugins.Runtime
{
    /// <summary>
    /// Represents handler of plugin response when using <see cref="PluginTimerWorker"/>. 
    /// The handler is invoked for each plugin response returned by executed plugin. 
    /// Based on the return value of <see cref="HandleResponse(IPluginResponse, string)"/> method, the worker can continue or stop execution.
    /// </summary>
    /// <remarks>The handler is not invoked if plugin returns <c>null</c> response.</remarks>
    public interface IPluginTimerWorkerResponseHandler
    {
        /// <summary>
        /// Handles plugin response.
        /// </summary>
        /// <param name="response">The plugin response to handle.</param>
        /// <param name="pluginName">The name of the executed plugin.</param>
        /// <returns><c>true</c> if response handled and worker can continue; <c>false</c> otherwise.</returns>
        bool HandleResponse(IPluginResponse response, string pluginName);
    }
}
