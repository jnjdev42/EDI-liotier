namespace LogiSyncLiotierEdi.Utils
{
    public static class AppSettingsUtils
    {
        private static IConfiguration _config;

        public static void AppSettingsConfigure(IConfiguration config)
        {
            _config = config;
        }

        public static T GetSetting<T>(string key)
        {
            return _config.GetValue<T>(key);
        }
    }
}
