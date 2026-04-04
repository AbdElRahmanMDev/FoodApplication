using Application.Common.Errors;
using Application.Common.Results;
using Application.Common.User;
using FluentValidation;
using MediatR;

namespace Application.Features
{
    public abstract class BaseRequestHandler<TRequest, TResponse>
            : IRequestHandler<TRequest, Result<TResponse>>
            where TRequest : IRequest<Result<TResponse>>
    {
        private readonly IValidator<TRequest> _validator;
        private readonly UserState _userState;
        protected BaseRequestHandler(IValidator<TRequest> validator, UserState userState)
        {
            _validator = validator;
            _userState = userState;
        }




        public async Task<Result<TResponse>> Handle(TRequest request, CancellationToken cancellationToken)
        {

            var validateResult = _validator.Validate(request);
            if (!validateResult.IsValid)
            {
                var errorMessage = string.Join(", ", validateResult.Errors.Select(e => e.ErrorMessage));
                return Result.Failure<TResponse>(Error.InValidInput, errorMessage);

            }
            return await HandleValidatedAsync(request, cancellationToken);

        }
        protected abstract Task<Result<TResponse>> HandleValidatedAsync(TRequest request, CancellationToken cancellationToken);
    }





}
