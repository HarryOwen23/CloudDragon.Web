using System;
using System.Threading.Tasks;
using CloudDragon.Application.Interfaces;
using CloudDragon.Application.Services; 
using CloudDragon.Infrastructure.AI;    
using CloudDragon.Infrastructure.Config;
using CloudDragon.Infrastructure.Persistence;
using CloudDragon.Web.Components;
using CloudDragon.Application.Mcp;
using CloudDragon.Application.Mcp.Tasks;
using DotNetEnv;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using CloudDragon.Application.Repositories;

namespace CloudDragon.Web
{
    /// <summary>
    /// Application entry point for the CloudDragon web app.
    /// Configures dependency injection, middleware, Semantic Kernel, and runs the server.
    /// </summary>
    public class Program
    {
        /// <summary>
        /// The main entry point for the CloudDragon web application.
        /// Configures the host, services, middleware pipeline, and runs the server.
        /// </summary>
        /// <param name="args">Command-line arguments passed to the application.</param>
        public static async Task Main(string[] args)
        {
            // Load environment variables from `.env` (for secrets like API keys)
            Env.Load();

            // Create the web application builder (for config + services)
            var builder = WebApplication.CreateBuilder(args);

            // Register EnemyGenerationService for dependency injection
            builder.Services.AddScoped<IEnemyGenerationService, EnemyGenerationService>();

            // Create default configuration (appsettings.json + env vars)
            builder.Services.AddRazorPages();
            builder.Services.AddServerSideBlazor();

            
            // app.MapFallbackToPage("/_Host");

            // Use builder.Configuration directly
            var configuration = builder.Configuration;

            // Bind CosmosDbOptions from configuration for IOptions<T> injection
            builder.Services.Configure<CosmosDbOptions>(configuration.GetSection("CosmosDb"));

            // --- Infrastructure registrations ---
            builder.Services.AddSingleton<CloudDragon.Application.Interfaces.ICosmosLoader, CloudDragon.Infrastructure.Persistence.Cosmos_Loader>();

            builder.Services.AddSingleton<IQueryTranslator, OpenAiQueryTranslator>(sp =>
            {
                var apiKey = configuration["OpenAI:ApiKey"];
                var model = configuration["OpenAI:Model"] ?? "gpt-5-mini";
                return new OpenAiQueryTranslator(apiKey, model);
            });

            // --- Repository registrations ---
            builder.Services.AddSingleton<ICharacterRepository>(sp =>
            {
                var queryTranslator = sp.GetRequiredService<IQueryTranslator>();
                var loader = sp.GetRequiredService<ICosmosLoader>();
                var options = sp.GetRequiredService<IOptions<CosmosDbOptions>>().Value;
                var charRepository = new CosmosCharacterRepository(queryTranslator, loader, options);
                return (ICharacterRepository) charRepository;
            });
            builder.Services.AddSingleton<CosmosCharacterRepository>();
            builder.Services.AddSingleton<BackupCharacterRepository>(sp =>
            {
                var backupFolder = Path.Combine(AppContext.BaseDirectory, "Backups");
                return new BackupCharacterRepository(backupFolder);
            });


            // Register Fallback repository as the default ICharacterRepository
            builder.Services.AddScoped<ICharacterRepository>(sp =>
            {
                var cosmosRepo = sp.GetRequiredService<CosmosCharacterRepository>();
                var backupRepo = sp.GetRequiredService<BackupCharacterRepository>();
                return new FallbackCharacterRepository(cosmosRepo, backupRepo);
            });

            builder.Services.AddScoped<ICharacterRepository, CharacterRepository>();

            // --- Core AI / Semantic Kernel registrations ---
            builder.Services.AddSingleton<Kernel>(sp =>
            {
                var config = sp.GetRequiredService<IConfiguration>();
                var apiKey = config["OpenAI:ApiKey"];
                var model = config["OpenAI:Model"] ?? "gpt-4";

                var kernelBuilder = Kernel.CreateBuilder();
                kernelBuilder.AddOpenAIChatCompletion(model, apiKey);
                return kernelBuilder.Build();
            });
            builder.Services.AddSingleton<IKernel>(sp =>
                new KernelAdapter(sp.GetRequiredService<Kernel>()));
            builder.Services.AddSingleton<SemanticKernelService>();

            // --- Plugin registrations ---
            builder.Services.AddTransient<CharacterGenerationPlugin>();
            builder.Services.AddTransient<CharacterSheetBuilderPlugin>();

            builder.Services.AddSingleton<IKernel, KernelAdapter>();
            builder.Services.AddScoped<DeckBuilderPlugin>();
            builder.Services.AddScoped<CombatCardGeneratorPlugin>();
            builder.Services.AddScoped<CharacterGenerationPlugin>();
            builder.Services.AddScoped<CharacterSheetBuilderPlugin>();
            builder.Services.AddScoped<EnemyAttackGeneratorPlugin>();
            builder.Services.AddScoped<EnemyGenerationPlugin>();
            builder.Services.AddScoped<PlayerAbilityGeneratorPlugin>();
            builder.Services.AddScoped<WorldbuildingPlugin>();
            builder.Services.AddScoped<NPCGeneratorPlugin>();
            builder.Services.AddScoped<SpellAbilityPlugin>();
            builder.Services.AddScoped<EncounterGeneratorPlugin>();
            builder.Services.AddSingleton<IDiceRoller, DiceRoller>();
            builder.Services.AddSingleton<Random>();

            // --- Domain/application service registrations ---
            builder.Services.AddScoped<ICharacterService, CharacterService>();
            builder.Services.AddScoped<ICharacterRepository, CosmosCharacterRepository>();
            builder.Services.AddScoped<CharacterGenerationPlugin>();
            builder.Services.AddSingleton<IStatBuilder, StatBuilder>(sp =>
                new StatBuilder(sp.GetService<IDiceRoller>()));

      

            // --- Blazor Server registrations ---
            builder.Services.AddRazorComponents().AddInteractiveServerComponents();

            var app = builder.Build();

            // Example MCP tasks (run after app is built)
            var processor = new McpProcessor();
            processor.AddTask(new PrintTask("Welcome to CloudDragon!"));
            await processor.ExecuteAllTasksAsync().ConfigureAwait(false);

            // Middleware
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAntiforgery();

            // Root component
            app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

            // Startup diagnostics
            Console.WriteLine($"[Startup] Environment: {app.Environment.EnvironmentName}");
            Console.WriteLine($"[Startup] Cosmos DB URI: {configuration["CosmosDb:EndpointURI"]}");
            Console.WriteLine($"[Startup] OpenAI Model: {configuration["OpenAI:Model"]}");

            app.Run();
        }

        public IEnumerable<string> GetAllClasses()
        {
            // Return an empty list or a default list as appropriate
            return new List<string>();
        }
    }
}
