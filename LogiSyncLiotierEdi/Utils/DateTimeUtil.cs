namespace LogiSyncLiotierEdi.Utils
{
    public static class DateTimeUtil
    {
        private static readonly TimeZoneInfo AppTimeZone =
            TimeZoneInfo.FindSystemTimeZoneById(AppSettingsUtils.GetSetting<string>("TimeZoneId"));

        public static DateTime UtcNowToAppLocal()
        {
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, AppTimeZone);
        }
        public static DateTime UtcToAppLocal(DateTime date)
        {
            if (date.Kind != DateTimeKind.Utc)
            {
                // Convertir en UTC en tenant compte du décalage horaire si nécessaire
                date = DateTime.SpecifyKind(date, DateTimeKind.Utc);
            }
            return TimeZoneInfo.ConvertTimeFromUtc(date, AppTimeZone);
        }
    }
}
