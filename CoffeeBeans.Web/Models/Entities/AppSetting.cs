namespace CoffeeBeans.Web.Models.Entities
{
    // جدول بسيط لتخزين إعدادات عامة للنظام (صف واحد بس دايماً)
    public class AppSetting
    {
        public int AppSettingId { get; set; }

        // تاريخ بداية العمل الفعلي - أي طلب قبل التاريخ ده بيتستبعد من كل التقارير
        // Nullable عشان لو الأدمن لسه معينوش، التقارير تحسب كل حاجة عادي (وضع التجربة/التطوير)
        public DateTime? BusinessStartDate { get; set; }
    }
}