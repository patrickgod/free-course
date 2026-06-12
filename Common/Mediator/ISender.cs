namespace free_course.Common.Mediator;

/// <summary>Dispatches commands and queries to their registered handler.</summary>
public interface ISender
{
    Task<TResponse> Send<TResponse>(IQuery<TResponse> query, CancellationToken cancellationToken = default);

    Task<TResponse> Send<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken = default);
}
