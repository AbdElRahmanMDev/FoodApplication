using Application.CQRS.Category.Commands;
using Application.DTOs.Category;
using Application.DTOs.User;
using Application.Features.Auth.Commands.Register;
using AutoMapper;
using Domain.Entities;

namespace Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Example mapping

            CreateMap<Category,CategoryResponseDTO>();
            CreateMap<CreateCategoryCommand, Category>();
            CreateMap<CreateUserCommand, User>();
            CreateMap<User, UserDto>();
        }
    }
}
