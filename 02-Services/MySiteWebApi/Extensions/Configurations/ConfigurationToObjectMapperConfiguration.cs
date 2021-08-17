using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MySiteShared.Models;

namespace MySiteWebApi.Extensions.Configurations
{
    public static class ConfigurationToObjectMapperConfiguration
    {
        public static void MapConfigurationToObject(this IServiceCollection services,
            IConfiguration configuration)
        {
            services.Configure<EmailSettings>(configuration.GetSection(nameof(EmailSettings)));
        }
    }
}