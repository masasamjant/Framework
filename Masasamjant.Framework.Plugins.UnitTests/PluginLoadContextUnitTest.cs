using Masasamjant.Plugins.Runtime;
using System.Runtime.CompilerServices;

namespace Masasamjant.Plugins
{
    [TestClass]
    public class PluginLoadContextUnitTest : UnitTest
    {
        [TestMethod]
        public void Test_Constructor()
        {
            var info = new PluginInfo(PluginAssemblyPath, PluginTypeName);
            var context = new PluginLoadContext(info);
            var assembly = context.Load();      
            Assert.IsNotNull(assembly);
            context.Unload();
        }

        [TestMethod]
        public void Test_Unload()
        {
            WeakReference contextReference = ExecuteAndUnload(out var assemblyReference);

            for (int i = 0; i < 10 && contextReference.IsAlive; i++)
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }

            Assert.IsFalse(contextReference.IsAlive, "PluginLoadContext not unloaded.");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static WeakReference ExecuteAndUnload(out WeakReference assemblyReference)
        {
            var info = new PluginInfo(PluginAssemblyPath, PluginTypeName);
            var context = new PluginLoadContext(info);
            var contextReference = new WeakReference(context, trackResurrection: true);

            var assembly = context.Load();
            assemblyReference = new WeakReference(assembly, trackResurrection: true);

            context.Unload();

            return contextReference;
        }
    }
}
