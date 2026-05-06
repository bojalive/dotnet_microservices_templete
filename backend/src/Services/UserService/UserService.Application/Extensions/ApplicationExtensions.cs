using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using UserService.Application.Consumers;

namespace UserService.Application.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(ApplicationExtensions).Assembly));

        services.AddValidatorsFromAssembly(typeof(ApplicationExtensions).Assembly);

        return services;
    }

    // Called from Program.cs when registering MassTransit consumers
    public static void ConfigureConsumers(MassTransit.IBusRegistrationConfigurator config)
    {
        config.AddConsumer<UserRegisteredConsumer>();
    }
}
