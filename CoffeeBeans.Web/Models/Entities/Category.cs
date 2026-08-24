using System.ComponentModel.DataAnnotations;

namespace CoffeeBeans.Web.Models.Entities
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        // ترتيب ظهور التصنيف في شاشة الكاشير
        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation Property
        public ICollection<Item> Items { get; set; } = new List<Item>();
    }
}