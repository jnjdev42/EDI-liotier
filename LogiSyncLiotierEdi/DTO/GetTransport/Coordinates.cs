namespace LogiSyncLiotierEdi.Dto.GetTransport
{
    public class Coordinates
    {
        public decimal Latitude { get; }
        public decimal Longitude { get; }

        public Coordinates(decimal latitude, decimal longitude)
        {
            Latitude = latitude;
            Longitude = longitude;
        }
    }
}
