namespace Masasamjant.Plugins.Stubs
{
    internal class PluginStub : IPlugin
    {
        public string Name => "Plugin Stub";

        public string Description => "Plugin Stub Description";

        public void Configure(IPluginConfiguration configuration)
        {
            if (configuration is PluginConfigurationStub stub)
                stub.IsConfigured = true;
        }

        public IPluginResponse Execute(IPluginRequest request)
        {
            if (request is PluginRequestStub stub)
            {
                stub.Builder.AppendLine("Executed: " + DateTime.Now);
                return new PluginResponseStub()
                {
                    Result = PluginResult.Success,
                    Data = stub.Data
                };
            }

            return new PluginResponseStub()
            {
                Result = PluginResult.Ignored
            };
        }
    }
}
