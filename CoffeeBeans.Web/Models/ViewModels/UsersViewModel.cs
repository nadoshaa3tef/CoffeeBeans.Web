using CoffeeBeans.Web.Models.Entities;

namespace CoffeeBeans.Web.Models.ViewModels
{
    public class UsersViewModel
    {
        public List<User> Users { get; set; } = new();
    }
}