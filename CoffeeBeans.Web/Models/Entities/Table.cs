namespace CoffeeBeans.Web.Models.Entities
{
    public enum TableStatus
    {
        Empty = 0,   // فارغة
        Occupied = 1 // مشغولة
    }

    public class Table
    {
        public int TableId { get; set; }

        public int TableNumber { get; set; }

        public TableStatus Status { get; set; } = TableStatus.Empty;

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}