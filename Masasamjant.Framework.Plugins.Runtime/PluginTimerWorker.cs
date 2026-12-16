using Masasamjant.ComponentModel;

namespace Masasamjant.Plugins.Runtime
{
    /// <summary>
    /// Represents <see cref="TimerWorker"/> that executes plugin when timer elapses.
    /// </summary>
    public sealed class PluginTimerWorker : TimerWorker
    {
        private readonly PluginInfo pluginInfo;
        private readonly IPluginRequestProvider pluginRequestProvider;
        private readonly IPluginTimerWorkerResponseHandler responseHandler;
        private readonly IPluginConfigurationProvider pluginConfigurationProvider;
        private readonly IRuntimePluginFactory runtimePluginFactory;

        /// <summary>
        /// Initializes new instance of the <see cref="PluginTimerWorker"/> class.
        /// </summary>
        /// <param name="executionInterval">The execution interval.</param>
        /// <param name="runtimePluginFactory">The runtime plugin factory.</param>
        /// <param name="pluginInfo">The plugin information.</param>
        /// <param name="responseHandler">The response handler.</param>
        /// <param name="pluginConfigurationProvider">The plugin configuration provider.</param>
        /// <param name="pluginRequestProvider">The plugin request provider.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="pluginInfo"/>, <paramref name="responseHandler"/>, <paramref name="pluginConfigurationProvider"/>, or <paramref name="pluginRequestProvider"/> is <c>null</c>.</exception>
        public PluginTimerWorker(TimeSpan executionInterval, IRuntimePluginFactory runtimePluginFactory, PluginInfo pluginInfo, IPluginTimerWorkerResponseHandler responseHandler, IPluginConfigurationProvider pluginConfigurationProvider, IPluginRequestProvider pluginRequestProvider)
            : base(executionInterval)
        {
            this.runtimePluginFactory = runtimePluginFactory ?? throw new ArgumentNullException(nameof(runtimePluginFactory));
            this.pluginInfo = pluginInfo ?? throw new ArgumentNullException(nameof(pluginInfo));
            this.responseHandler = responseHandler ?? throw new ArgumentNullException(nameof(responseHandler));
            this.pluginConfigurationProvider = pluginConfigurationProvider ?? throw new ArgumentNullException(nameof(pluginConfigurationProvider));
            this.pluginRequestProvider = pluginRequestProvider ?? throw new ArgumentNullException(nameof(pluginRequestProvider));
        }

        /// <summary>
        /// Initializes new instance of the <see cref="PluginTimerWorker"/> class.
        /// </summary>
        /// <param name="executionInterval">The execution interval.</param>
        /// <param name="runtimePluginFactory">The runtime plugin factory.</param>
        /// <param name="pluginInfo">The plugin information.</param>
        /// <param name="responseHandler">The response handler.</param>
        /// <param name="pluginConfigurationProvider">The plugin configuration provider.</param>
        /// <param name="pluginRequest">The plugin request.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="pluginInfo"/>, <paramref name="responseHandler"/>, or <paramref name="pluginConfigurationProvider"/> is <c>null</c>.</exception>
        public PluginTimerWorker(TimeSpan executionInterval, IRuntimePluginFactory runtimePluginFactory, PluginInfo pluginInfo, IPluginTimerWorkerResponseHandler responseHandler, IPluginConfigurationProvider pluginConfigurationProvider, IPluginRequest? pluginRequest)
            : this(executionInterval, runtimePluginFactory, pluginInfo, responseHandler, pluginConfigurationProvider, StaticPluginRequestProvider.GetOrAdd(pluginInfo, pluginRequest))
        { }

        /// <summary>
        /// Initializes new instance of the <see cref="PluginTimerWorker"/> class.
        /// </summary>
        /// <param name="executionInterval">The execution interval.</param>
        /// <param name="runtimePluginFactory">The runtime plugin factory.</param>
        /// <param name="pluginInfo">The plugin information.</param>
        /// <param name="responseHandler">The response handler.</param>
        /// <param name="pluginConfiguration">The plugin configuration.</param>
        /// <param name="pluginRequestProvider">The plugin request provider.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="pluginInfo"/>, <paramref name="responseHandler"/>, or <paramref name="pluginRequestProvider"/> is <c>null</c>.</exception>
        public PluginTimerWorker(TimeSpan executionInterval, IRuntimePluginFactory runtimePluginFactory, PluginInfo pluginInfo, IPluginTimerWorkerResponseHandler responseHandler, IPluginConfiguration? pluginConfiguration, IPluginRequestProvider pluginRequestProvider)
            : this(executionInterval, runtimePluginFactory, pluginInfo, responseHandler, StaticPluginConfigurationProvider.GetOrAdd(pluginInfo, pluginConfiguration), pluginRequestProvider)
        { }

        /// <summary>
        /// Initializes new instance of the <see cref="PluginTimerWorker"/> class.
        /// </summary>
        /// <param name="executionInterval">The execution interval.</param>
        /// <param name="runtimePluginFactory">The runtime plugin factory.</param>
        /// <param name="pluginInfo">The plugin information.</param>
        /// <param name="responseHandler">The response handler.</param>
        /// <param name="pluginConfiguration">The plugin configuration. </param>
        /// <param name="pluginRequest">The plugin request.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="pluginInfo"/> or <paramref name="responseHandler"/> is <c>null</c>.</exception>
        public PluginTimerWorker(TimeSpan executionInterval, IRuntimePluginFactory runtimePluginFactory, PluginInfo pluginInfo, IPluginTimerWorkerResponseHandler responseHandler, IPluginConfiguration? pluginConfiguration, IPluginRequest? pluginRequest)
            : this(executionInterval, runtimePluginFactory, pluginInfo, responseHandler, pluginConfiguration, StaticPluginRequestProvider.GetOrAdd(pluginInfo, pluginRequest))
        { }

        /// <summary>
        /// Executes the plugin in a loop, applying configuration, processing requests, and handling responses until
        /// cancellation is requested or processing stops.
        /// </summary>
        /// <remarks>Exceptions from execution are caught and passed to the error event pipeline.
        /// Processing then follows the selected behavior: ignore, retry, cancel, or rethrow.</remarks>
        /// <param name="cancellationToken">Signals when to stop the execution loop.</param>Thrown when the error handler returns an unsupported error behavior value.
        protected override void Run(CancellationToken cancellationToken)
        {
            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    IPluginResponse? response;
                    IPluginRequest? request = pluginRequestProvider.GetPluginRequest(pluginInfo);
                    string pluginName;
                    var pluginConfiguration = pluginConfigurationProvider.GetPluginConfiguration(pluginInfo);

                    using (var runtimePlugin = runtimePluginFactory.CreatePlugin(pluginInfo))
                    {
                        pluginName = runtimePlugin.Name;
                        runtimePlugin.Configure(pluginConfiguration);
                        response = runtimePlugin.Execute(request);
                    }

                    if (response != null)
                    {
                        if (!responseHandler.HandleResponse(response, pluginName))
                            break;
                    }
                }
            }
            catch (Exception exception)
            {
                var errorArgs = RaiseErrorEvent(exception);

                switch (errorArgs.ErrorBehavior)
                {
                    case ErrorBehavior.Ignore:
                    case ErrorBehavior.Retry:
                        break;
                    case ErrorBehavior.Cancel:
                        return;
                    case ErrorBehavior.Throw:
                        throw;
                    default:
                        throw new NotSupportedException($"Error behavior '{errorArgs.ErrorBehavior}' is not supported.");
                }
            }
        }

        private ComponentModel.ErrorEventArgs RaiseErrorEvent(Exception exception)
        {
            var errorArgs = new ComponentModel.ErrorEventArgs(GetType(), "Run", exception, pluginInfo);

            try
            {
                OnError(errorArgs);
            }
            catch (Exception)
            {
                errorArgs.ErrorBehavior = ErrorBehavior.Throw;
            }

            return errorArgs;
        }
    }
}
