using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MySiteShared.Filters;
using MySiteShared.Midlewares;
using MySiteWebApi.Extensions.Configurations;
using Microsoft.OpenApi.Models;
using MySiteWebApi.Configuration;

namespace MySiteShared
{
	public class Startup
    {
        private IConfiguration Configuration { get; }

        private IWebHostEnvironment _environment;
        
        public Startup(IConfiguration configuration, IWebHostEnvironment env)
        {
            Configuration = configuration;
            _environment = env;
        }
        
        public void ConfigureServices(IServiceCollection services)
        {
            services.ConfigureDatabase(Configuration);
            services.ConfigureAuth(Configuration);
            services.ConfigureCqrs();
            services.MapConfigurationToObject(Configuration);
            services.ConfigureRequiredServices();
            services.ConfigureSwagger();

            services.AddMvc(options => options.Filters.Add<ModalStateActionFilter>());
            services.AddControllers(options => options.AllowEmptyInputInBodyModelBinding = true);
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseStatusCodePages();
            }

            app.UseMiddleware(typeof(ExceptionHandlerMiddleware));

            app.UseRouting();

            app.UseCors("localhost");

            app.UseAuthentication();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            app.UseSwaggerHelper();
        }
    }
}
