using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using NotificationService.Application.Consumers;

namespace NotificationService.Application.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(ApplicationExtensions).Assembly));

        services.AddValidatorsFromAssembly(typeof(ApplicationExtensions).Assembly);

        return services;
    }

    public static void ConfigureConsumers(MassTransit.IBusRegistrationConfigurator config)
    {
        config.AddConsumer<UserRegisteredConsumer>();
        config.AddConsumer<NotificationRequestedConsumer>();
    }
}
