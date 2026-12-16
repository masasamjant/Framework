using Masasamjant.ComponentModel;

namespace Masasamjant.Plugins.Runtime
{
    /// <summary>
    /// Represents <see cref="ThreadWorker"/> that executes plugin in separate thread.
    /// </summary>
    public class PluginThreadWorker : ThreadWorker
    {
        private readonly PluginInfo pluginInfo;
        private readonly IPluginConfigurationProvider pluginConfigurationProvider;
        private readonly IPluginRequestProvider pluginRequestProvider;
        private readonly IPluginThreadWorkerResponseHandler responseHandler;
        private readonly IRuntimePluginFactory runtimePluginFactory;

        /// <summary>
        /// Initializes new instance of the <see cref="PluginThreadWorker"/> class.
        /// </summary>
        /// <param name="threadName">The name of the thread.</param>
        /// <param name="runtimePluginFactory">The runtime plugin factory.</param>
        /// <param name="pluginInfo">The plugin information.</param>
        /// <param name="responseHandler">The response handler.</param>
        /// <param name="pluginConfigurationProvider">The plugin configuration provider.</param>
        /// <param name="pluginRequestProvider">The plugin request provider.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="pluginInfo"/>, <paramref name="responseHandler"/>, <paramref name="pluginConfigurationProvider"/>, or <paramref name="pluginRequestProvider"/> is <c>null</c>.</exception>
        public PluginThreadWorker(string? threadName, IRuntimePluginFactory runtimePluginFactory, PluginInfo pluginInfo, IPluginThreadWorkerResponseHandler responseHandler, IPluginConfigurationProvider pluginConfigurationProvider, IPluginRequestProvider pluginRequestProvider) 
            : base(threadName)
        {
            this.runtimePluginFactory = runtimePluginFactory ?? throw new ArgumentNullException(nameof(runtimePluginFactory));
            this.pluginInfo = pluginInfo ?? throw new ArgumentNullException(nameof(pluginInfo));
            this.responseHandler = responseHandler ?? throw new ArgumentNullException(nameof(responseHandler));
            this.pluginConfigurationProvider = pluginConfigurationProvider ?? throw new ArgumentNullException(nameof(pluginConfigurationProvider));
            this.pluginRequestProvider = pluginRequestProvider ?? throw new ArgumentNullException(nameof(pluginRequestProvider));
        }

        /// <summary>
        /// Initializes new instance of the <see cref="PluginThreadWorker"/> class.
        /// </summary>
        /// <param name="threadName">The name of the thread.</param>
        /// <param name="runtimePluginFactory">The runtime plugin factory.</param> 
        /// <param name="pluginInfo">The plugin information.</param>
        /// <param name="responseHandler">The response handler.</param>
        /// <param name="pluginConfigurationProvider">The plugin configuration provider.</param>
        /// <param name="pluginRequest">The plugin request.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="pluginInfo"/>, <paramref name="responseHandler"/>, or <paramref name="pluginConfigurationProvider"/> is <c>null</c>.</exception>
        public PluginThreadWorker(string? threadName, IRuntimePluginFactory runtimePluginFactory, PluginInfo pluginInfo, IPluginThreadWorkerResponseHandler responseHandler, IPluginConfigurationProvider pluginConfigurationProvider, IPluginRequest? pluginRequest)
            : this(threadName, runtimePluginFactory, pluginInfo, responseHandler, pluginConfigurationProvider, StaticPluginRequestProvider.GetOrAdd(pluginInfo, pluginRequest))
        { }

        /// <summary>
        /// Initializes new instance of the <see cref="PluginThreadWorker"/> class.
        /// </summary>
        /// <param name="threadName">The name of the thread.</param>
        /// <param name="runtimePluginFactory">The runtime plugin factory.</param>
        /// <param name="pluginInfo">The plugin information.</param>
        /// <param name="responseHandler">The response handler.</param>
        /// <param name="pluginConfiguration">The plugin configuration.</param>
        /// <param name="pluginRequestProvider">The plugin request provider.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="pluginInfo"/>, <paramref name="responseHandler"/>, or <paramref name="pluginRequestProvider"/> is <c>null</c>.</exception>
        public PluginThreadWorker(string? threadName, IRuntimePluginFactory runtimePluginFactory, PluginInfo pluginInfo, IPluginThreadWorkerResponseHandler responseHandler, IPluginConfiguration? pluginConfiguration, IPluginRequestProvider pluginRequestProvider)
            : this(threadName, runtimePluginFactory, pluginInfo, responseHandler, StaticPluginConfigurationProvider.GetOrAdd(pluginInfo, pluginConfiguration), pluginRequestProvider)
        { }

        /// <summary>
        /// Initializes new instance of the <see cref="PluginThreadWorker"/> class.
        /// </summary>
        /// <param name="threadName">The name of the thread.</param>
        /// <param name="runtimePluginFactory">The runtime plugin factory.</param>
        /// <param name="pluginInfo">The plugin information.</param>
        /// <param name="responseHandler">The response handler.</param>
        /// <param name="pluginConfiguration">The plugin configuration.</param>
        /// <param name="pluginRequest">The plugin request.</param>
        /// <exception cref="ArgumentNullException">If <paramref name="pluginInfo"/> or <paramref name="responseHandler"/> is <c>null</c>.</exception>
        public PluginThreadWorker(string? threadName, IRuntimePluginFactory runtimePluginFactory, PluginInfo pluginInfo, IPluginThreadWorkerResponseHandler responseHandler, IPluginConfiguration? pluginConfiguration, IPluginRequest? pluginRequest)
            : this(threadName, runtimePluginFactory, pluginInfo, responseHandler, pluginConfiguration, StaticPluginRequestProvider.GetOrAdd(pluginInfo, pluginRequest))
        { }

        /// <summary>
        /// Gets or sets the maximum delay thread will take between plugin executions.
        /// This property can be used to ensure that worker will not delay plugin execution for too long, 
        /// if response handler happens to return delay that is not accepted. Default value is one minute.
        /// </summary>
        public TimeSpan MaxPluginExecutionDelay { get; set; } = TimeSpan.FromMinutes(1);

        /// <summary>
        /// Executes plugin in worker thread.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        protected override void Run(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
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

                    var delay = responseHandler.HandleResponse(response, pluginName);

                    if (delay.HasValue && delay.Value > TimeSpan.Zero)
                    {
                        if (delay.Value > MaxPluginExecutionDelay)
                            delay = MaxPluginExecutionDelay;

                        Thread.Sleep(delay.Value);
                    }
                    else
                        break;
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
