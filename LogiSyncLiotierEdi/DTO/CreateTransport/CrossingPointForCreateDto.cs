namespace LogiSyncLiotierEdi.DTO.CreateTransport
{
    public class CrossingPointForCreateDto
    {
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string StartHour { get; set; }
        public string EndHour { get; set; }
        public string RealDate { get; set; }
        public string RealHour { get; set; }
        public string Name { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string CityName { get; set; }
        public decimal? Latitude { get; set; }
        public string Memo { get; set; }
        public string Reference {  get; set; }
        public string AddressName { get; set; }
        public decimal? Longitude { get; set; }
        public string PostalCode { get; set; }
        public int Position { get; set; }
        public int CountryId { get; set; }
        public int CrossingPointTypeId { get; set; }
        public bool SaveAddress { get; set; }
        public bool IsAddressApproximativelyLocated { get; set; }
        public string ScheduleDate { get; set; }
        public string ScheduleHour { get; set; }
        public decimal? Weight { get; set; }
        public decimal? LoadLength { get; set; }
        public decimal? Volume { get; set; }
        public int? PaletQuantity { get; set; }
    }
}
