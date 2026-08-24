using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeBeans.Web.Models.Entities
{
    public enum PaymentStatus
    {
        Unpaid = 0,
        PartiallyPaid = 1,
        Paid = 2
    }

    public class Order
    {
        public int OrderId { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;

        public int DailyOrderNumber { get; set; }

        public int? TableId { get; set; }
        public Table? Table { get; set; }

        public int? DailySequenceId { get; set; }
        public DailySequence? DailySequence { get; set; }

        public int? CashierUserId { get; set; }
        public User? CashierUser { get; set; }

        public string? CashierName { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal SubTotal { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal ServiceAmount { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal GrandTotal { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PaidAmount { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal RemainingAmount { get; set; }

        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;

        public DateTime OrderDate { get; set; } = DateTime.Now;

        // الطلب الملغي بيفضل موجود في قاعدة البيانات (للمراجعة) لكن مستبعد من كل التقارير
        public bool IsCancelled { get; set; } = false;
        public DateTime? CancelledAt { get; set; }
        public string? CancelledByName { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}