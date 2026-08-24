using CoffeeBeans.Web.Models.Entities;

namespace CoffeeBeans.Web.Models.ViewModels
{
    public class MenuViewModel
    {
        public List<Category> Categories { get; set; } = new();
        public List<Item> Items { get; set; } = new();
    }
}