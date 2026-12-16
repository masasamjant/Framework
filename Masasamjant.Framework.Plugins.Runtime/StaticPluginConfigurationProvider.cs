using System.Collections.Concurrent;

namespace Masasamjant.Plugins.Runtime
{
    internal sealed class StaticPluginConfigurationProvider : IPluginConfigurationProvider
    {
        private static readonly StaticPluginConfigurationProvider instance = new StaticPluginConfigurationProvider();

        private readonly ConcurrentDictionary<PluginInfo, IPluginConfiguration?> configurations;

        public static StaticPluginConfigurationProvider GetOrAdd(PluginInfo plugin, IPluginConfiguration? pluginConfiguration)
        {
            ArgumentNullException.ThrowIfNull(plugin);
            instance.RegisterPluginConfiguration(plugin, pluginConfiguration);
            return instance;
        }

        public IPluginConfiguration? GetPluginConfiguration(PluginInfo pluginInfo)
        {
            ArgumentNullException.ThrowIfNull(pluginInfo);
            configurations.TryGetValue(pluginInfo, out var pluginConfiguration);
            return pluginConfiguration;
        }

        private StaticPluginConfigurationProvider()
        {
            configurations = new ConcurrentDictionary<PluginInfo, IPluginConfiguration?>();
        }

        private void RegisterPluginConfiguration(PluginInfo plugin, IPluginConfiguration? pluginConfiguration)
        {
            configurations.AddOrUpdate(plugin, pluginConfiguration, (key, oldValue) => pluginConfiguration);
        }
    }
}