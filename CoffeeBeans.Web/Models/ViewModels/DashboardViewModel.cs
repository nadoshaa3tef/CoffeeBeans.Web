namespace CoffeeBeans.Web.Models.ViewModels
{
    public class DashboardViewModel
    {
        // إحصائيات اليوم
        public int TodayOrdersCount { get; set; }
        public decimal TodayNetIncome { get; set; }

        // مقارنة بالأمس
        public decimal YesterdayNetIncome { get; set; }
        public decimal ChangePercentage { get; set; }

        // بيانات آخر 7 أيام للرسم البياني
        public List<DailySalesPoint> Last7DaysSales { get; set; } = new();

        // بيانات آخر 30 يوم (شهري)
        public List<DailySalesPoint> Last30DaysSales { get; set; } = new();

        // الأصناف الأكثر مبيعاً
        public List<BestSellerItem> BestSellers { get; set; } = new();

        // ==== التقرير الشهري (جديد) ====
        public decimal MonthlyNetIncome { get; set; }
        public int MonthlyOrdersCount { get; set; }
        public List<BestSellerItem> MonthlyBestSellers { get; set; } = new();
    }

    public class DailySalesPoint
    {
        public DateTime Date { get; set; }
        public decimal Total { get; set; }
        public int OrdersCount { get; set; }
    }

    public class BestSellerItem
    {
        public string ItemName { get; set; } = string.Empty;
        public int TotalQuantity { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    // ==================== صفحة تصفية وقفل اليومية ====================

    public class DayClosingViewModel
    {
        public int DailySequenceId { get; set; }
        public DateTime BusinessDate { get; set; }
        public bool IsClosed { get; set; }
        public DateTime? ClosedAt { get; set; }

        // إحصائيات الشيفت
        public int TotalOrdersCount { get; set; }
        public decimal TotalPaidAmount { get; set; }
        public decimal TotalGrandAmount { get; set; }
        public decimal TotalRemainingAmount { get; set; }

        // للتنقل بين الشيفتات
        public int? PrevSequenceId { get; set; }
        public int? NextSequenceId { get; set; }

        // كل أوردرات الشيفت ده
        public List<DayClosingOrderRow> Orders { get; set; } = new();
    }

    public class DayClosingOrderRow
    {
        public int OrderId { get; set; }
        public int DailyOrderNumber { get; set; }
        public string TableNumber { get; set; } = string.Empty;
        public decimal GrandTotal { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
    }
}