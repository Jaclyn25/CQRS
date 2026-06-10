using FluentValidation;
using MediatR;

namespace CQRS.PipelineBehavoir
{
    public class PipeLineRequest<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
     where TRequest : IRequest<TResponse>
     where TResponse : IResult
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;
        public PipeLineRequest(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }
        public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            // catch validation errors
            var context = new ValidationContext<TRequest>(request);
            var failures = _validators
                .Select(v => v.Validate(context))
                .SelectMany(result => result.Errors)
                .Where(f => f != null)
                .ToList();
            // if exists any error, throw exception  move from pre to post
            if (failures.Any())
            {
                throw new ValidationException(failures);
            }
            // else return next from pre 
            return next();
        }
    }
}
