using Masasamjant.Plugins.Runtime;

namespace Masasamjant.Plugins
{
    [TestClass]
    public class PluginHelperUnitTest : UnitTest
    {
        [TestMethod]
        public void Test_GetAssemblyPlugins()
        {
            var assemblyPath = PluginAssemblyPath;
            var plugins = PluginHelper.GetAssemblyPlugins(assemblyPath);
            Assert.IsNotNull(plugins);
            Assert.AreEqual(1, plugins.Count);
            var pluginInfo = plugins.First();
            Assert.AreEqual(assemblyPath, pluginInfo.AssemblyFilePath);
            Assert.AreEqual(PluginTypeName, pluginInfo.PluginTypeName);
            Assert.ThrowsExactly<ArgumentNullException>(() => PluginHelper.GetAssemblyPlugins(null!));
            Assert.ThrowsExactly<ArgumentNullException>(() => PluginHelper.GetAssemblyPlugins(""));
            Assert.ThrowsExactly<ArgumentNullException>(() => PluginHelper.GetAssemblyPlugins("  "));
            Assert.ThrowsExactly<FileNotFoundException>(() => PluginHelper.GetAssemblyPlugins("NonExistingFile.dll"));
        }
    }
}
