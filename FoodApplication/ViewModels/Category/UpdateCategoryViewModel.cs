namespace FoodApplication.ViewModels.Category
{
    public record UpdateCategoryRequestViewModel(Guid Id, string Name, string Description);
    
    public record UpdateCategoryResponseViewModel(string Name);
}
