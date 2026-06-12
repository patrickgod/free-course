using System.Collections.Concurrent;
using System.Reflection;

namespace free_course.Common.Mediator;

public sealed class Sender(IServiceProvider serviceProvider) : ISender
{
    private static readonly ConcurrentDictionary<Type, (Type HandlerType, MethodInfo HandleMethod)> HandlerCache = new();

    public Task<TResponse> Send<TResponse>(IQuery<TResponse> query, CancellationToken cancellationToken = default)
        => Dispatch<TResponse>(typeof(IQueryHandler<,>), query, cancellationToken);

    public Task<TResponse> Send<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken = default)
        => Dispatch<TResponse>(typeof(ICommandHandler<,>), command, cancellationToken);

    private Task<TResponse> Dispatch<TResponse>(Type handlerDefinition, object request, CancellationToken cancellationToken)
    {
        var (handlerType, handleMethod) = HandlerCache.GetOrAdd(request.GetType(), requestType =>
        {
            var closedHandlerType = handlerDefinition.MakeGenericType(requestType, typeof(TResponse));
            return (closedHandlerType, closedHandlerType.GetMethod("Handle")!);
        });

        var handler = serviceProvider.GetRequiredService(handlerType);
        return (Task<TResponse>)handleMethod.Invoke(handler, [request, cancellationToken])!;
    }
}
