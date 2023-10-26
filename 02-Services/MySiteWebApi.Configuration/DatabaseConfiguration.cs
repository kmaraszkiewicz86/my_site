using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MySiteWebApi.Infrastructure.Database.DatabaseContexts;

namespace MySiteWebApi.Configuration
{
	public static class DatabaseConfiguration
	{
		public static void ConfigureDatabase(this IServiceCollection services,
			IConfiguration configuration)
		{
			services.AddDbContext<AppDbContext>(options =>
			{
				options.UseSqlServer(configuration
					.GetSection("StringConnections")["Dev"], builder =>
                    {
                        builder.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
                    });
			});
		}
	}
}