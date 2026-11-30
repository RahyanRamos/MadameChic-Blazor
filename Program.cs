using DotNetEnv;
using DotNetEnv.Configuration;
using MadameChic_Blazor.Components;
using MadameChic_Blazor.Data;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace MadameChic_Blazor
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var arquivoEnv = Path.Combine(builder.Environment.ContentRootPath, ".env");
            if (File.Exists(arquivoEnv))
            {
                builder.Configuration.AddDotNetEnv(arquivoEnv, LoadOptions.NoEnvVars());
                builder.Configuration.AddEnvironmentVariables().AddCommandLine(args);
            }

            var cultura = CultureInfo.GetCultureInfo("pt-BR");
            CultureInfo.DefaultThreadCurrentCulture = cultura;
            CultureInfo.DefaultThreadCurrentUICulture = cultura;

            var conexao = builder.Configuration.GetConnectionString("MadameChic")
                ?? throw new InvalidOperationException("Configure a conexão MadameChic.");
            builder.Services.AddDbContextFactory<LojaDbContext>(options => options.UseMySQL(conexao));

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseHttpsRedirection();

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
