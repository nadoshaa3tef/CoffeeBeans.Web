namespace CoffeeBeans.Web.Models.ViewModels
{
    public class SaveOrderRequest
    {
        public int? TableId { get; set; }
        public decimal ServiceAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public List<SaveOrderItemRequest> Items { get; set; } = new();
    }

    public class SaveOrderItemRequest
    {
        public int ItemId { get; set; }
        public int Quantity { get; set; }
    }
}