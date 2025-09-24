namespace LogiSyncLiotierEdi.Models
{
    public class Entity
    {
        public DateTime? CreationDateTime { get; set; }
        public DateTime? ModificationDateTime { get; set; }

        protected Entity()
        {
            CreationDateTime = DateTime.UtcNow;
        }
    }
}
