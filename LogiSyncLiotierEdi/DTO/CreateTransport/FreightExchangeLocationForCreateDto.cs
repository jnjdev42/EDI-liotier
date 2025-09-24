namespace LogiSyncLiotierEdi.DTO.CreateTransport
{
    public class FreightExchangeLocationForCreateDto
    {
        public string LoadingPostalCode { get; set; }
        public string LoadingCityName { get; set; }
        public int LoadingCountryId { get; set; }
        public string DeliveryPostalCode { get; set; }
        public string DeliveryCityName { get; set; }
        public int DeliveryCountryId { get; set; }
    }
}