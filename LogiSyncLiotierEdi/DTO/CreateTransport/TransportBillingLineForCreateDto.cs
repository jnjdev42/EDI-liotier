namespace LogiSyncLiotierEdi.DTO.CreateTransport
{
    public class TransportBillingLineForCreateDto
    {
        public int ItemId { get; set; }
        public int CurrencyId { get; set; }
        public int? SalesVATCodeId { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Quantity { get; set; }
        public int SalesUnitId { get; set; }
        public bool IsMain { get; set; }
    }
}