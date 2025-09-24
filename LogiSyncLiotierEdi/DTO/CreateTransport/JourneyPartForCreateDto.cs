namespace LogiSyncLiotierEdi.DTO.CreateTransport
{
    public class JourneyPartForCreateDto
    {
        public ICollection<CrossingPointForCreateDto> CrossingPoints { get; set; }
        public ICollection<Object> Charterings { get; set; }
        public int Km { get; set; }
        public int BaseDuration { get; set; }
        public string HereMapRequestResult { get; set; }
        public decimal? CostPrice { get; set; }
    }
}
