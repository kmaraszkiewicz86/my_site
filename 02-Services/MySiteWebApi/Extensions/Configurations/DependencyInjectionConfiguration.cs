using Microsoft.Extensions.DependencyInjection;
using MySiteShared.Services.Implementations;
using MySiteShared.Services.Interfaces;
using MySiteWebApi.Services.Implementations;
using MySiteWebApi.Services.Interfaces;

namespace MySiteWebApi.Extensions.Configurations
{
    public static class DependencyInjectionConfiguration
    {
        public static void ConfigureRequiredServices(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IPersonalDataService, PersonalDataService>();
            services.AddScoped<IStringCharactersRemover, JsInjectionStringCharacterRemover>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IResumeService, ResumeService>();
            services.AddScoped<IPdfCvService, PdfCvService>();
        }
    }
}
