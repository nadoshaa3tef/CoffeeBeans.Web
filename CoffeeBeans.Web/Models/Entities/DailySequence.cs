namespace CoffeeBeans.Web.Models.Entities
{
    public class DailySequence
    {
        public int DailySequenceId { get; set; }

        // تاريخ بداية اليومية دي
        public DateTime BusinessDate { get; set; } = DateTime.Today;

        // آخر رقم طلب اتاخد في اليومية دي
        public int LastOrderNumber { get; set; } = 0;

        // هل اليومية دي اتقفلت وللا لسه شغالة
        public bool IsClosed { get; set; } = false;

        public DateTime? ClosedAt { get; set; }

        // كل الأوردرات اللي اتعملت في الشيفت ده
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}