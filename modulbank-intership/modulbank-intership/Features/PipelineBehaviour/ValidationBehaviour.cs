
// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
using FluentValidation;
using MediatR;

namespace ModulBankIntership.Features.PipelineBehaviour
{
    public class ValidationBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        // ReSharper disable once ConvertToPrimaryConstructor так читаемость, чем у основного конструктора
        public ValidationBehaviour(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var failures = _validators
                .Select(v => v.Validate(request))
                .SelectMany(result => result.Errors)
                .Where(f => f != null)
                .ToList();

#pragma warning disable CA1860
            if (failures.Any())
#pragma warning restore CA1860
            {
                throw new FluentValidation.ValidationException(failures);
            }

            return await next(cancellationToken);
        }
    }
}
