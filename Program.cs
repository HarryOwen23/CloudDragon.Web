using CloudDragon.Web.Components;
using CloudDragon.Application.Interfaces;
using CloudDragon.Application.Services;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using CloudDragon.Infrastructure.Persistence;
using CloudDragon.Infrastructure.Config;

namespace CloudDragon.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            // Register EnemyGenerationPlugin if needed
            builder.Services.AddScoped<EnemyGenerationPlugin>();
            builder.Services.AddScoped  <NPCGeneratorPlugin>();

            // Register the correct EnemyGenerationService
            builder.Services.AddScoped<IEnemyGenerationService, EnemyGenerationService>();

            // Register CosmosDbOptions from configuration
            builder.Services.Configure<CosmosDbOptions>(
                builder.Configuration.GetSection("CosmosDb"));

            // Register ICosmosLoader as a singleton or scoped service
            builder.Services.AddScoped<ICosmosLoader, CosmosLoader>();

            // Register your data service
            builder.Services.AddScoped<IYourCosmosService, YourCosmosService>();

            if (CosmosDbIsAvailable())
            {
                builder.Services.AddScoped<ICharacterRepository, CosmosCharacterRepository>();
            }
            else
            {
                builder.Services.AddScoped<ICharacterRepository>(sp =>
                    new BackupCharacterRepository(".//CloudDragon.Infrastructure//Persistence//Backups//"));
            }

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAntiforgery();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
