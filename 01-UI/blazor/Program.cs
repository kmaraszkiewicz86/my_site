using MySiteBlazorUI.Services.Bridges;
using MySiteBlazorUI.Services.Implementations;
using MySiteBlazorUI.Services.Interfaces;
using MySiteUI.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

builder.AddHttpService<IBasicPersonalDataService, BasicPersonalDataService>();
builder.AddHttpService<IResumeService, ResumeService>();
builder.AddHttpService<IContactDataService, ContactDataService>();
builder.AddHttpService<ICvHttpService, CvHttpService>();
builder.AddHttpService<IEmailService, EmailService>();

builder.Services.AddScoped<INavigationCssForLinkBridge, NavigationCssForLinkBridge>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}


app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
