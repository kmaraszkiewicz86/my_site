using Microsoft.Extensions.DependencyInjection;

namespace MySiteWebApi.Extensions.Configurations
{
    public static class CorsConfiguration
    {
        public static void ConfigureCqrs(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("localhost", builder =>
                {
                    builder.WithOrigins("http://localhost:4200")
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });
        }
    }
}