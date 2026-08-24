using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeBeans.Web.Models.Entities
{
    public class Item
    {
        public int ItemId { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        // مسار صورة الصنف (اختياري)
        public string? ImageUrl { get; set; }

        // لون الكارت لو مفيش صورة (Hex code) مثال: #6f4e37
        [StringLength(20)]
        public string? ColorCode { get; set; }

        public bool IsAvailable { get; set; } = true;

        // Foreign Key
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}