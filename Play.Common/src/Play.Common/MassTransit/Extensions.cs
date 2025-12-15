using System.Reflection; // 1. Ez hiányzott az Assembly-hez
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using MassTransit;
using Play.Common.Settings;
using GreenPipes;

namespace Play.Common.MassTransit
{
    public static class Extensions // 2. static-nak kell lennie!
    {
        public static IServiceCollection AddMassTransitWithRabbitMq(this IServiceCollection services)
        {
            // 3. builder.Services helyett simán 'services'
            services.AddMassTransit(configure =>
            {
                configure.AddConsumers(Assembly.GetEntryAssembly());

                configure.UsingRabbitMq((context, configurator) =>
                {
                    // Itt kérjük le a konfigurációt a context-ből
                    var configuration = context.GetRequiredService<IConfiguration>();
                    
                    var serviceSettings = configuration
                        .GetSection(nameof(ServiceSettings))
                        .Get<ServiceSettings>();

                    // 4. builder.configuration helyett a fenti 'configuration' változót használjuk
                    var rabbitMQSettings = configuration
                        .GetSection(nameof(RabbitMQSettings))
                        .Get<RabbitMQSettings>();

                    // Ellenőrzés, hogy ne szálljon el null reference-szel, ha nincs beállítva
                    if (rabbitMQSettings != null)
                    {
                        configurator.Host(rabbitMQSettings.Host);
                        
                        // Tipp: Érdemes használni a ServiceName-et a queue nevéhez, hogy szép legyen
                        // configurator.ConfigureEndpoints(context, new KebabCaseEndpointNameFormatter(serviceSettings.ServiceName, false));
                        configurator.ConfigureEndpoints(context);
                    }

                    configurator.UseMessageRetry(retryConfigurator =>
                    {
                        retryConfigurator.Interval(3, TimeSpan.FromSeconds(5));
                    });
                });
            });

            // 5. Itt is 'services' kell a builder.Services helyett
            services.AddMassTransitHostedService();

            return services;
        }
    }
}