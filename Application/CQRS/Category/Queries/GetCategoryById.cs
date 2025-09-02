using Application.Common.Enums;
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
    public record GetCategoryById(int categoryId) : IRequest<RequestResult<CategoryResponseDTO>>;

    public class GetCategoryByIdHandler : IRequestHandler<GetCategoryById, RequestResult<CategoryResponseDTO>>  
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public GetCategoryByIdHandler(ICategoryRepository categoryRepository,IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;

        }
        public async Task<RequestResult<CategoryResponseDTO>> Handle(GetCategoryById request, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetByIdAsync(request.categoryId);
            if (category is null)
                return RequestResult<CategoryResponseDTO>.Failure(ErrorCode.NotFound, "Category not found");

            var response= _mapper.Map<CategoryResponseDTO>(category); 
            return RequestResult<CategoryResponseDTO>.Success(response,"Category is found");
            
        }

       
    }


}
