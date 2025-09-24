namespace LogiSyncLiotierEdi.DTO.CreateTransport
{
    public class TransportForCreateDto
    {
        public string Label { get; set; }
        public int? DriverId { get; set; }
        public bool Locked { get; set; }
        public int AgencyId { get; set; }
        public decimal Weight { get; set; }
        public int Km { get; set; }
        public int Co2 { get; set; }
        public int? ItemQuantity { get; set; }
        public int ThirdPartyId { get; set; }
        public string FirstLoadingDate { get; set; }
        public string LastDeliveryDate { get; set; }
        public bool Litigation { get; set; }
        public bool Internal { get; set; }
        public int? PaletNumber { get; set; }
        public decimal LoadLength { get; set; }
        public string CustomerReference { get; set; }
        public bool HazardGoods { get; set; }
        public bool Spot { get; set; }
        public string InternalMemo { get; set; }
        public string DriverMemo { get; set; }
        public string CustomerMemo { get; set; }
        public bool CreditNote { get; set; }
        public string CustomerContactName { get; set; }
        public string CustomerPhone { get; set; }
        public string SupplierContactName { get; set; }
        public string SupplierPhone { get; set; }
        public int? LinkedTransportId { get; set; }
        public bool UniqueInvoice { get; set; }
        public int? MinTemperature { get; set; }
        public int? MaxTemperature { get; set; }
        public int? GoodTypeId { get; set; }
        public ICollection<TransportFreightExchangeTruckTypeForCreateDto> TransportFreightExchangeTruckTypes { get; set; }
        public ICollection<TransportBillingLineForCreateDto> TransportBillingLines { get; set; }
        public ICollection<JourneyPartForCreateDto> JourneyParts { get; set; }
        public bool IsPlanned { get; set; }
        public int? CharteringUserId { get; set; }
        public bool IsDirectInvoice { get; set; }
        public bool IsFullLoad { get; set; }
        public string EntryDateTime { get; set; }
        public ICollection<FreightExchangeLocationForCreateDto> FreightExchangeLocations { get; set; }
        public bool SentToB2PWeb { get; set; }
        public bool SentToTimocom { get; set; }
        public bool SentToTeleroute { get; set; }
        public decimal? FreightExchangeOfferPrice { get; set; }
        public int? ContactId { get; set; }
        public List<Object> Tags { get; set; }
        public string Number { get; set; }
    }
}
