using System;
using System.Threading.Tasks;
using CloudDragon.Infrastructure.AI;
using CloudDragon.Infrastructure.Config;
using CloudDragon.Infrastructure.Persistence;
using CloudDragon.Web.Components;
using CloudDragon.Application.Mcp;
using CloudDragon.Application.Mcp.Tasks;
using CloudDragon.Application.Interfaces;    
using CloudDragon.Application.Services;     
using DotNetEnv;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;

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

            // Build configuration from appsettings.json + environment variables
            var configuration = ConfigurationBuilderHelper.BuildConfiguration();

            // Bind CosmosDbOptions from configuration for IOptions<T> injection
            builder.Services.Configure<CosmosDbOptions>(configuration.GetSection("CosmosDb"));

            // --- Infrastructure registrations ---

            // Register the Cosmos DB loader (infra class implements the shared application interface)
            builder.Services.AddSingleton<CloudDragon.Infrastructure.Persistence.ICosmosLoader>(
                sp => new CloudDragon.Infrastructure.Persistence.Cosmos_Loader(
                    sp.GetRequiredService<IOptions<CosmosDbOptions>>()
                ));

            // Register the OpenAI query translator (for natural language -> Cosmos SQL)
            builder.Services.AddSingleton<IQueryTranslator, OpenAiQueryTranslator>(sp =>
            {
                var apiKey = configuration["OpenAI:ApiKey"];
                var model = configuration["OpenAI:Model"] ?? "gpt-4";
                return new OpenAiQueryTranslator(apiKey, model);
            });

            // Character repository (wraps query translation and Cosmos logic)
            builder.Services.AddSingleton<CosmosCharacterRepository>();
            // Register ICharacterRepository to use CosmosCharacterRepository
            builder.Services.AddSingleton<ICharacterRepository>(sp =>
                (ICharacterRepository)sp.GetRequiredService<CosmosCharacterRepository>());

            // --- Core AI / Semantic Kernel ---

            // Register the Microsoft.SemanticKernel Kernel with OpenAI ChatCompletion
            builder.Services.AddSingleton<Kernel>(sp =>
            {
                var config = sp.GetRequiredService<IConfiguration>();
                var apiKey = config["OpenAI:ApiKey"];
                var model = config["OpenAI:Model"] ?? "gpt-4";

                var kernelBuilder = Kernel.CreateBuilder();
                kernelBuilder.AddOpenAIChatCompletion(model, apiKey);
                return kernelBuilder.Build();
            });

            // Bridge SK Kernel -> app's IKernel adapter (mockable)
            builder.Services.AddSingleton<IKernel>(sp =>
                new KernelAdapter(sp.GetRequiredService<Kernel>()));

            // Centralized SK service (prompt invocation + JSON fence cleanup)
            builder.Services.AddSingleton<SemanticKernelService>();

            // --- Domain/application services required by plugins ---
            // Replace CharacterService / StatBuilder with your actual concrete types if different.
            builder.Services.AddSingleton<ICharacterService, CharacterService>(sp =>
                new CharacterService(sp.GetRequiredService<ICharacterRepository>()));

            builder.Services.AddSingleton<IStatBuilder, StatBuilder>(sp =>
                new StatBuilder(sp.GetService<IDiceRoller>()));
            
            // --- Plugins that depend on SemanticKernelService (and other services) ---
            builder.Services.AddTransient<CharacterGenerationPlugin>();
            builder.Services.AddTransient<CharacterSheetBuilderPlugin>();
            // (register additional plugins here if needed)

            // Razor Components (Blazor Server) with interactive rendering
            builder.Services.AddRazorComponents().AddInteractiveServerComponents();

            // Example MCP tasks
            var processor = new McpProcessor();
            processor.AddTask(new PrintTask("Welcome to CloudDragon!"));
            await processor.ExecuteAllTasksAsync();

            var app = builder.Build();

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
    }
}
