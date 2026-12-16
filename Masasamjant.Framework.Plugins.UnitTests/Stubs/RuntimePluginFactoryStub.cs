using Masasamjant.Plugins.Runtime;

namespace Masasamjant.Plugins.Stubs
{
    internal class RuntimePluginFactoryStub : IRuntimePluginFactory
    {
        public IRuntimePlugin CreatePlugin(PluginInfo info)
        {
            return new RuntimePluginStub(new PluginStub());
        }
    }
}
