using CoffeeBeans.Web.Models.Entities;

namespace CoffeeBeans.Web.Models.ViewModels
{
    public class PosViewModel
    {
        public List<Category> Categories { get; set; } = new();
        public List<Table> Tables { get; set; } = new();
    }
}