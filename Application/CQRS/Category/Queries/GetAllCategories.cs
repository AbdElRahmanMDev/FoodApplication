using Application.Common.Results;
using Application.DTOs.Category;
using AutoMapper;
using Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.CQRS.Category.Queries
{
    public record  GetAllCategories : IRequest<RequestResult<IEnumerable<CategoryResponseDTO>>>;

    public class GetAllCategoriesHandler : IRequestHandler<GetAllCategories, RequestResult<IEnumerable<CategoryResponseDTO>>>
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        public GetAllCategoriesHandler(ICategoryRepository categoryRepository,IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }
        public async Task<RequestResult<IEnumerable<CategoryResponseDTO>>> Handle(GetAllCategories request, CancellationToken cancellationToken)
        {
            var categories = await _categoryRepository.GetAllAsync();

            return RequestResult<IEnumerable<CategoryResponseDTO>>.Success(
                 _mapper.Map<IEnumerable<CategoryResponseDTO>>(categories)
             );
        }
    }


}
