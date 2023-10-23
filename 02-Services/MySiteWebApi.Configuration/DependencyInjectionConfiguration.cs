using Microsoft.Extensions.DependencyInjection;
using MySiteWebApi.Application.Handlers.QueryHandlers;
using MySiteWebApi.Domain.Database.Queries;
using MySiteWebApi.Domain.Email;
using MySiteWebApi.Domain.Pdf;
using MySiteWebApi.Domain.Services;
using MySiteWebApi.Infrastructure.Database.Queries;
using MySiteWebApi.Infrastructure.Email;
using MySiteWebApi.Infrastructure.Pdf;
using MySiteWebApi.Infrastructure.Services;

namespace MySiteWebApi.Configuration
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
