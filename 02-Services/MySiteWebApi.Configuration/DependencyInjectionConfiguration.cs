using Microsoft.Extensions.DependencyInjection;
using MySiteShared.Services.Implementations;
using MySiteShared.Services.Interfaces;
using MySiteWebApi.Application.Handlers.QueryHandlers;
using MySiteWebApi.Domain.Database.Queries;
using MySiteWebApi.Infrastructure.Database.Queries;
using MySiteWebApi.Services.Implementations;
using MySiteWebApi.Services.Interfaces;

namespace MySiteWebApi.Extensions.Configurations
{
	public static class DependencyInjectionConfiguration
    {
        public static void ConfigureRequiredServices(this IServiceCollection services)
        {
            services.AddMediatR(options =>
            {
                options.RegisterServicesFromAssembly(typeof(GetBasicDataQueryHandler).Assembly);
            });

            services.AddScoped<IPersonalDataService, PersonalDataService>();
            services.AddScoped<IStringCharactersRemover, JsInjectionStringCharacterRemover>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IResumeService, ResumeService>();
            services.AddScoped<IPdfCvService, PdfCvService>();
        }
    }
}
