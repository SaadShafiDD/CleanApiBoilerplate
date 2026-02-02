using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Company.Template.Infrastructure.Extensions
{
    public static class CorsExtensions
    {
        public static IServiceCollection AddCorsConfiguration(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var corsSection = configuration.GetSection("Cors");
            var allowedOrigins = corsSection.GetSection("AllowedOrigins")
                                             .Get<string[]>() ?? [];

            services.AddCors(options =>
            {
                options.AddPolicy("DefaultCors", builder =>
                {
                    if (allowedOrigins.Length > 0)
                        builder.WithOrigins(allowedOrigins);

                    if (corsSection.GetValue<bool>("AllowAnyMethod"))
                        builder.AllowAnyMethod();

                    if (corsSection.GetValue<bool>("AllowAnyHeader"))
                        builder.AllowAnyHeader();

                    if (corsSection.GetValue<bool>("AllowCredentials"))
                        builder.AllowCredentials();
                });
            });

            return services;
        }
    }
}
