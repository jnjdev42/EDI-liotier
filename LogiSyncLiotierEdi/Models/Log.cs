using System.ComponentModel.DataAnnotations.Schema;

namespace LogiSyncLiotierEdi.Models
{
    public class Log : Entity
    {
        public int LogId { get; set; }
        public string Message { get; set; }
        public int? TransportId { get; set; }
        [ForeignKey("TransportId")]
        public Transport Transport { get; set; }
    }
}
