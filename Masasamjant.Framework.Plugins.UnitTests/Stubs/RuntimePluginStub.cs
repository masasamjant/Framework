using Masasamjant.Plugins.Runtime;

namespace Masasamjant.Plugins.Stubs
{
    internal class RuntimePluginStub : IRuntimePlugin
    {
        private readonly IPlugin plugin;

        public RuntimePluginStub(IPlugin plugin)
        {
            this.plugin = plugin;
        }

        public string Name => plugin.Name;

        public string Description => plugin.Description;

        public void Configure(IPluginConfiguration configuration)
        {
            plugin.Configure(configuration);
        }

        public void Dispose()
        {
            if (plugin is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }

        public IPluginResponse Execute(IPluginRequest request)
        {
            return plugin.Execute(request);
        }
    }
}
