using System.Reflection;

namespace free_course.Common.Mediator;

public static class MediatorServiceCollectionExtensions
{
    /// <summary>Registers the <see cref="ISender"/> and all command/query handlers found in <paramref name="assembly"/>.</summary>
    public static IServiceCollection AddMediator(this IServiceCollection services, Assembly assembly)
    {
        services.AddScoped<ISender, Sender>();

        var handlerDefinitions = new[] { typeof(IQueryHandler<,>), typeof(ICommandHandler<,>) };

        var registrations =
            from type in assembly.GetTypes()
            where type is { IsAbstract: false, IsInterface: false }
            from handlerInterface in type.GetInterfaces()
            where handlerInterface.IsGenericType
                  && handlerDefinitions.Contains(handlerInterface.GetGenericTypeDefinition())
            select (handlerInterface, type);

        foreach (var (handlerInterface, type) in registrations)
        {
            services.AddScoped(handlerInterface, type);
        }

        return services;
    }
}
