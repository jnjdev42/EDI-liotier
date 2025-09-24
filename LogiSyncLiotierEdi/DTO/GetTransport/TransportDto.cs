using System.Text.Json.Serialization;

namespace LogiSyncLiotierEdi.Dto.GetTransport { 
    public class TransportDto
    {
        [JsonPropertyName("transportId")]
        public int TransportId { get; set; }
        public string Label { get; set; }
        public bool Locked { get; set; }
        public decimal Weight { get; set; }
        public int ItemQuantity { get; set; }
        public DateTime FirstLoadingDate { get; set; }
        public DateTime LastDeliveryDate { get; set; }
        public bool Litigation { get; set; }
        public bool Internal { get; set; }
        public int? PaletNumber { get; set; }
        public decimal LoadLength { get; set; }
        public string CustomerReference { get; set; }
        public int? MinTemperature { get; set; }
        public int? MaxTemperature { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal TotalVat { get; set; }
        public decimal TotalPriceVAT { get; set; }
        public decimal TotalPurchasePrice { get; set; }
        public decimal Margin { get; set; }
        public decimal MarginPercent { get; set; }
        public bool HazardGoods { get; set; }
        public bool Spot { get; set; }
        public bool Multimodal { get; set; }
        public int Km { get; set; }
        public int Co2 { get; set; }
        public string InternalMemo { get; set; }
        public string LitigationMemo { get; set; }
        public string DriverMemo { get; set; }
        public string CustomerMemo { get; set; }
        public string CustomerContactName { get; set; }
        public string CustomerPhone { get; set; }
        public string SupplierContactName { get; set; }
        public string SupplierPhone { get; set; }
        public bool CreditNote { get; set; }
        public string Number { get; set; }
        public bool UniqueInvoice { get; set; }
        public string CreationDateTime { get; set; }
        public string ModificationDateTime { get; set; }
        public string UserCreated { get; set; }
        public string UserModified { get; set; }
        public bool IsDirectInvoice { get; set; }
        public int? CharteringUserId { get; set; }
        public bool IsFullLoad { get; set; }
        public string EntryDateTime { get; set; }
        public int? GoodTypeId { get; set; }
        public bool SentToB2PWeb { get; set; }
        public bool SentToTimocom { get; set; }
        public int? ContactId { get; set; }
        public bool SentToTeleroute { get; set; }
        public decimal? FreightExchangeOfferPrice { get; set; }
    }
}
