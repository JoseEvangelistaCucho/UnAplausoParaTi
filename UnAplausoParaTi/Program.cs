using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Configuration;
using Serilog;
using UnAplausoParaTi.Infraestructure;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews();
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddRazorPages();

        var configuration = builder.Configuration;
        builder.Services.AddInfrastructure(configuration);
        builder.Services.AddLogging(logging =>
        {
            logging.AddEventLog();
        });

        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(builder =>
            {

                builder.AllowAnyOrigin()
                       .AllowAnyHeader()
                       .AllowAnyMethod();
            });
        });

        builder.Services.AddAuthentication(options =>
        {
            options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        })
        .AddCookie(options =>
        {
            options.LoginPath = "/Login/index";          // dónde redirigir si no autenticado
           // options.AccessDeniedPath = "/Login/index";  // dónde redirigir si no autorizado
            options.SlidingExpiration = true;
        });

        builder.Services.AddAuthorization(options =>
        {
            // Ejemplos de políticas
            //options.AddPolicy("RequireHR", p => p.RequireRole("RRHH"));
            // (Opcional) Hacer que TODAS las rutas requieran login por defecto:
            // options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
        });


        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Login}/{action=Index}/{id?}");

        app.Run();
    }
}