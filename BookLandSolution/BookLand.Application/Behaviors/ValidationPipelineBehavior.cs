
using BookLand.Application.Dtos.Wrappers;
using System.Reflection;

namespace BookLand.Application.Behaviors
{
    internal class ValidationPipelineBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>, IValidateMe
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationPipelineBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async ValueTask<TResponse> Handle(
            TRequest request,
            MessageHandlerDelegate<TRequest, TResponse> next,
            CancellationToken cancellationToken)
        {
            if (!_validators.Any())
                return await next(request, cancellationToken);

            var context = new ValidationContext<TRequest>(request);
            var validationResults = await Task
                .WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .ToList();

            if (!failures.Any())
                return await next(request, cancellationToken);

            var errorMessages = failures.Select(f => f.ErrorMessage).ToList();

            // Create the correct generic failure response based on TResponse
            return CreateFailureResponse(errorMessages);
        }

        private static TResponse CreateFailureResponse(List<string> messages)
        {
            var responseType = typeof(TResponse);

            // Case 1: TResponse is ResponseWrapper<T> or IResponseWrapper<T>
            if (responseType.IsGenericType)
            {
                var genericDef = responseType.GetGenericTypeDefinition();

                if (genericDef == typeof(ResponseWrapper<>) ||
                    genericDef == typeof(IResponseWrapper<>))
                {
                    var dataType = responseType.GetGenericArguments()[0];

                    // Invoke ResponseWrapper<DataType>.Fail(List<string>)
                    var failMethod = typeof(ResponseWrapper<>)
                        .MakeGenericType(dataType)
                        .GetMethod("Fail", BindingFlags.Public | BindingFlags.Static, null,
                            new[] { typeof(List<string>) }, null);

                    if (failMethod != null)
                    {
                        var result = failMethod.Invoke(null, new object[] { messages });
                        return (TResponse)result;
                    }
                }
            }

            // Case 2: TResponse is non-generic IResponseWrapper or ResponseWrapper
            if (responseType == typeof(IResponseWrapper) ||
                responseType == typeof(ResponseWrapper))
            {
                return (TResponse)(object)ResponseWrapper.Fail(messages);
            }

            throw new InvalidOperationException(
                $"Cannot create validation failure response for type {responseType.Name}. " +
                $"TResponse must implement IResponseWrapper or IResponseWrapper<T>.");
        }
    }
}
