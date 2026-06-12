namespace free_course.Common.Mediator;

/// <summary>A request that reads state and returns <typeparamref name="TResponse"/> without causing side effects.</summary>
public interface IQuery<TResponse>;
