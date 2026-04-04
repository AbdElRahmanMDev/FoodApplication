using Application.Common.Errors;
using Application.Common.Results;
using Application.Common.User;
using Application.DTOs.User;
using Domain.Entities;
using FluentValidation;
using Mapster;
using MediatR;
using Restaurants.Domain.Repositories.GenericRepository;

namespace Application.Features.ORDER_MANAGEMENT.Commands.AddToCart
{
    public record AddToCartCommand(Guid MenuItemId, int? Quantity = 1) : IRequest<Result<CartDto>>;

    public class AddToCartCommandValidator : AbstractValidator<AddToCartCommand>
    {
        public AddToCartCommandValidator()
        {
            RuleFor(x => x.MenuItemId)
            .NotEmpty().WithMessage("Menu item must be selected.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than 0.");
        }

    }



    public class AddToCartCommandHandler : BaseRequestHandler<AddToCartCommand, CartDto>
    {
        private readonly UserState _userState;
        private readonly IGenericRepository<Cart> _cartRepository;
        private readonly IGenericRepository<CartItem> _cartItemRepository;
        private readonly IGenericRepository<MenuItem> _menuItemRepository;
        public AddToCartCommandHandler(IValidator<AddToCartCommand> validator,
            UserState userState,
         IGenericRepository<Cart> cartRepository,
        IGenericRepository<CartItem> cartItemRepository,
        IGenericRepository<MenuItem> menuItemRepository) : base(validator, userState)
        {
            _cartRepository = cartRepository;
            _cartItemRepository = cartItemRepository;
            _menuItemRepository = menuItemRepository;
            _userState = userState;
        }

        protected override async Task<Result<CartDto>> HandleValidatedAsync(AddToCartCommand request, CancellationToken cancellationToken)
        {
            var userId = _userState.Id;
            //I need to check MenuItem is exist or not
            var menuItem = await _menuItemRepository.GetByIdAsync(request.MenuItemId);
            if (menuItem is null)
            {
                return Result.Failure<CartDto>(MenuItemError.NotFound, "Menu Item not found");
            }


            var cart = _cartRepository.GetWithInclude(x => x.UserId == userId, x => x.Items).SingleOrDefault();

            if (cart is null)
            {
                cart = new Cart()
                {
                    UserId = userId,
                    Items = new List<CartItem>()
                    {
                        new CartItem()
                        {
                            MenuItemId=request.MenuItemId,
                            Quantity=request.Quantity??1,
                            UnitPrice=menuItem.Price*request.Quantity??1
                        }
                    }
                };
                cart.TotalAmount = cart.Items.Sum(x => x.UnitPrice);
                await _cartRepository.AddAsync(cart);


            }
            else
            {
                var cartItem = _cartItemRepository.Get(x => x.CartId == cart.Id && x.MenuItemId == request.MenuItemId).SingleOrDefault();
                if (cartItem is null)
                {
                    var newItem = new CartItem
                    {
                        CartId = cart.Id,
                        MenuItemId = request.MenuItemId,
                        Quantity = request.Quantity ?? 1,
                        UnitPrice = menuItem.Price * (request.Quantity ?? 1)
                    };

                    await _cartItemRepository.AddAsync(newItem);
                    cart.TotalAmount = cart.Items.Sum(x => x.UnitPrice);
                    await _cartRepository.UpdateAsync(cart);
                }
                else
                {
                    cartItem.Quantity += request.Quantity ?? 1;
                    cartItem.UnitPrice += request.Quantity ?? 1 * menuItem.Price;

                    await _cartItemRepository.UpdateAsync(cartItem);
                    await _cartItemRepository.SaveChangesAsync();

                }

            }
            await _cartRepository.SaveChangesAsync();


            var cartDto = cart.Adapt<CartDto>();


            return Result<CartDto>.Success(new CartDto(Id: cart.Id, UserId: cart.UserId, TotalAmount: cart.TotalAmount));






        }
    }



}
