using System.Collections.Concurrent;

namespace Masasamjant.Plugins.Runtime
{
    internal sealed class StaticPluginRequestProvider : IPluginRequestProvider
    {
        private static readonly StaticPluginRequestProvider instance = new StaticPluginRequestProvider();
        private readonly ConcurrentDictionary<PluginInfo, IPluginRequest?> requests;

        public IPluginRequest? GetPluginRequest(PluginInfo pluginInfo)
        {
            ArgumentNullException.ThrowIfNull(pluginInfo);
            requests.TryGetValue(pluginInfo, out var pluginRequest);
            return pluginRequest;
        }

        public static StaticPluginRequestProvider GetOrAdd(PluginInfo plugin, IPluginRequest? pluginRequest)
        {
            ArgumentNullException.ThrowIfNull(plugin);
            instance.RegisterPluginRequest(plugin, pluginRequest);
            return instance;
        }

        private StaticPluginRequestProvider()
        {
            requests = new ConcurrentDictionary<PluginInfo, IPluginRequest?>();
        }

        private void RegisterPluginRequest(PluginInfo plugin, IPluginRequest? pluginRequest)
        {
            requests.AddOrUpdate(plugin, pluginRequest, (key, oldValue) => pluginRequest);
        }
    }
}
