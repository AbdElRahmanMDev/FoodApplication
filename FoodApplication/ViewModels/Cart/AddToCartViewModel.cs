namespace FoodApplication.ViewModels.Cart
{
    public record AddToCartViewModel(Guid MenuItemId, int? Quantity = 1);

}
