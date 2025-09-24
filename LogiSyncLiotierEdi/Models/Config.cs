namespace LogiSyncLiotierEdi.Models
{
    public class Config : Entity
    {
        /// <summary>
        /// Id primaryKey
        /// </summary>
        public int ConfigId { get; set; }
        /// <summary>
        /// Counter for EdiOrderNumber, incremented by 1 each time a new Edi order is created
        /// </summary>
        public int EdiOrderNumberCounter { get; set; }
    }
}