using Application.Behaviors;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // 1. Find and register ALL MediatR handlers in this project automatically
            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

            //2.Add the validation rulebook
            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

            // 2. Register logging middleware — runs before every handler
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));

            // 3. Register validation middleware — runs before every handler
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            return services; // 4. Return so we can chain calls
        }
    }
}