using Masasamjant.Plugins.Runtime;

namespace Masasamjant.Plugins
{
    [TestClass]
    public class RuntimePluginFactoryUnitTest : UnitTest
    {
        [TestMethod]
        public void Test_CreatePlugin()
        {
            var runtimePluginFactory = new RuntimePluginFactory();
            var info = new PluginInfo(PluginAssemblyPath, PluginTypeName);
            var plugin = runtimePluginFactory.CreatePlugin(info);
            Assert.IsNotNull(plugin);
            Assert.IsInstanceOfType(plugin, typeof(IRuntimePlugin));

            info = PluginHelper.GetAssemblyPlugins(PluginAssemblyPath).First();
            plugin = runtimePluginFactory.CreatePlugin(info);
            Assert.IsNotNull(plugin);
            Assert.IsInstanceOfType(plugin, typeof(IRuntimePlugin));
        }
    }
}
