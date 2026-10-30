using Masasamjant.Plugins.Runtime;
using NSubstitute;

namespace Masasamjant.Plugins
{
    [TestClass]
    public class RuntimePluginUnitTest : UnitTest
    {
        [TestMethod]
        public void Test_Constructor()
        {
            var plugin = Substitute.For<IPlugin>();
            plugin.Description.Returns(x => "Test Plugin");
            plugin.Name.Returns(x => "TestPlugin");

            var info = new PluginInfo(PluginAssemblyPath, PluginTypeName);
            var context = new PluginLoadContext(info);

            var runtimePlugin = new RuntimePlugin(context, plugin);
            Assert.AreEqual("TestPlugin", runtimePlugin.Name);
            Assert.AreEqual("Test Plugin", runtimePlugin.Description);
            
            Assert.ThrowsExactly<ArgumentNullException>(() => new RuntimePlugin(null!, plugin));
            Assert.ThrowsExactly<ArgumentNullException>(() => new RuntimePlugin(context, null!));
        }

        [TestMethod]
        public void Test_Configure()
        {
            var configuration = Substitute.For<IPluginConfiguration>();
            var plugin = Substitute.For<IPlugin>();
            var info = new PluginInfo(PluginAssemblyPath, PluginTypeName);
            var context = new PluginLoadContext(info);
            var runtimePlugin = new RuntimePlugin(context, plugin);
            runtimePlugin.Configure(configuration);
            plugin.Received(1).Configure(configuration);
            runtimePlugin.Dispose();
            Assert.ThrowsExactly<ObjectDisposedException>(() => runtimePlugin.Configure(configuration));
        }

        [TestMethod]
        public void Test_Execute()
        {
            var response = Substitute.For<IPluginResponse>();
            var request = Substitute.For<IPluginRequest>();
            var plugin = Substitute.For<IPlugin>();
            plugin.Execute(request).Returns(response);
            var info = new PluginInfo(PluginAssemblyPath, PluginTypeName);
            var context = new PluginLoadContext(info);
            var runtimePlugin = new RuntimePlugin(context, plugin);
            var runtimeResponse = runtimePlugin.Execute(request);
            Assert.IsTrue(ReferenceEquals(response, runtimeResponse));
            plugin.Received(1).Execute(request);
            runtimePlugin.Dispose();
            Assert.ThrowsExactly<ObjectDisposedException>(() => runtimePlugin.Execute(request));
        }
    }
}
