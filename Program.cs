using CloudDragon.Web.Components;
using CloudDragon.Application.Interfaces;
using CloudDragon.Application.Services;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;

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

            // Bind CosmosDb settings
            var cosmosDbConfig = builder.Configuration.GetSection("CosmosDb").Get<CosmosDbConfig>();

            // Register CosmosClient as singleton
            builder.Services.AddSingleton(s =>
                new CosmosClient(cosmosDbConfig.EndpointURI, cosmosDbConfig.PrimaryKey)
            );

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
