namespace LogiSyncLiotierEdi.Models
{
    public class Transport : Entity
    {
        public int TransportId { get; set; }
        public int ExternalTransportId { get; set; }
        public string CustomerReference { get; set; }
        public string Number { get; set; }
        public int CustomerId { get; set; }
        public virtual ICollection<Log> Logs { get; set; }
    }
}
