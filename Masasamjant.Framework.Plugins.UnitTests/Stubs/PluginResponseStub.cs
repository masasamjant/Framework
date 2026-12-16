namespace Masasamjant.Plugins.Stubs
{
    internal class PluginResponseStub : IPluginResponse
    {
        public PluginResult Result { get; set; }

        public string Error { get; set; } = string.Empty;

        public string Data { get; set; } = string.Empty;
    }
}
