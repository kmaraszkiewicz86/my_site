using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace MySiteWebApi.Extensions.Configurations
{
    public static class CqrsConfiguration
    {
        public static void ConfigureCqrs(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("localhost", builder =>
                {
                    builder.WithOrigins("http://localhost:5000", "http://kmaraszkiewicz86.pl", "http://kmaraszkiewicz86.pl.hostingasp.pl")
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });
        }
    }
}