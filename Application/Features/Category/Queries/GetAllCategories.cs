using Application.Common.Results;
using Application.Common.User;
using Application.DTOs.Category;
using AutoMapper;
using Domain.Interfaces;
using MediatR;

namespace Application.CQRS.Category.Queries
{
    public record GetAllCategories : IRequest<RequestResult<IEnumerable<CategoryResponseDTO>>>;

    public class GetAllCategoriesHandler : IRequestHandler<GetAllCategories, RequestResult<IEnumerable<CategoryResponseDTO>>>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        private readonly UserState _userState;
        public GetAllCategoriesHandler(ICategoryRepository categoryRepository, IMapper mapper, UserState userState)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _userState = userState;
        }
        public async Task<RequestResult<IEnumerable<CategoryResponseDTO>>> Handle(GetAllCategories request, CancellationToken cancellationToken)
        {
            var userId = _userState.Id;


            var categories = await _categoryRepository.GetAllAsync();

            return RequestResult<IEnumerable<CategoryResponseDTO>>.Success(
                 _mapper.Map<IEnumerable<CategoryResponseDTO>>(categories)
             );
        }
    }


}
