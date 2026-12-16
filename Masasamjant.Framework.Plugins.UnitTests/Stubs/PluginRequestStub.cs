using System.Text;

namespace Masasamjant.Plugins.Stubs
{
    public class PluginRequestStub : IPluginRequest
    {
        public StringBuilder Builder { get; } = new StringBuilder();

        public string Data { get; set; } = string.Empty;
    }
}
