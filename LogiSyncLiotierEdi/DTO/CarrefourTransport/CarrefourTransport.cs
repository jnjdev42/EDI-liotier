namespace LogiSyncLiotierEdi.DTO.CarrefourTransport
{
    public class CarrefourTransport
    {
        public CarrefourJourneyPart Voyage { get; set; }
        public List<CarrefourCrossingPoint> Stops { get; set; }
    }
}
