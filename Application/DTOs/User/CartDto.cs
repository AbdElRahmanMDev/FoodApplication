namespace Application.DTOs.User
{
    public record CartDto(
     Guid Id,
     Guid UserId,
     decimal TotalAmount);
}
//    List<CartItemDto> Items
//);

//   public record CartItemDto(
//       Guid MenuItemId,
//       decimal UnitPrice,
//       int Quantity
//   )
//   {
//       public decimal Subtotal => UnitPrice * Quantity;
//   }



