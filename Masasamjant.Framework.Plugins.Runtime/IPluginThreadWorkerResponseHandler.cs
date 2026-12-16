namespace Masasamjant.Plugins.Runtime
{
    /// <summary>
    /// Represents handler of plugin response when using <see cref="PluginThreadWorker"/>. 
    /// The handler is invoked for each plugin response returned by executed plugin. 
    /// Based on the return value of <see cref="HandleResponse(IPluginResponse, string)"/> method, the worker can continue after a specifed delay or stop execution.
    /// </summary>
    public interface IPluginThreadWorkerResponseHandler
    {
        /// <summary>
        /// Handles plugin response.
        /// </summary>
        /// <param name="response">The plugin response to handle.</param>
        /// <param name="pluginName">The name of the executed plugin.</param>
        /// <returns>A time how long thread should wait before next execution. If <c>null</c> or less than or equal to zero, then the thread should stop execution.</returns>
        TimeSpan? HandleResponse(IPluginResponse? response, string pluginName);
    }
}
