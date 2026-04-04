using Application.CQRS.Category.Commands;
using AutoMapper;
using Domain.Interfaces;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Moq;

namespace MyApp.UnitTests.Application
{
    public class CreateCategoryHandlerTests
    {
        //private readonly Mock<ICategoryRepository> _categoryRepository;
        //private readonly Mock<CreateCategoryCommand> _createCategoryCommand;
        //private readonly Mock<CreateCategoryHandler> _createCategoryHandler;

        //private readonly IGenericRepository<Domain.Entities.Category> _categoryRepository;
        //private readonly IMapper _mapper;
        //private readonly ILogger<CreateCategoryHandler> _logger;
        //private readonly IValidator<CreateCategoryCommand> _validator;



        private readonly Mock<ICategoryRepository> _categoryRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<ILogger<CreateCategoryHandler>> _mockLogger;
        private readonly Mock<IValidator<CreateCategoryCommand>> _mockValidator;

        private readonly CreateCategoryHandler _handler;

        public CreateCategoryHandlerTests()
        {
            _categoryRepository = new Mock<ICategoryRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockLogger = new Mock<ILogger<CreateCategoryHandler>>();
            _mockValidator = new Mock<IValidator<CreateCategoryCommand>>();
            _handler = new CreateCategoryHandler(_categoryRepository.Object, _mockMapper.Object, _mockLogger.Object, _mockValidator.Object);

        }

        [Fact]
        public async Task Handle_ShouldReturnSuccess_WhenCategoryCreated()
        {

        }
    }
}
