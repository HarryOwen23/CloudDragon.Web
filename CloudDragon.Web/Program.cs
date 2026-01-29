using Blazored.LocalStorage;
using CloudDragon.Application.Interfaces;
using CloudDragon.Application.Services;
using CloudDragon.Infrastructure.Config;
using CloudDragon.Infrastructure.Persistence;
using CloudDragon.Infrastructure.Services;
using CloudDragon.Web.Components;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// UI + Blazor
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddBlazoredLocalStorage();

// Options
var cosmosSection = builder.Configuration.GetSection("CosmosDb");
builder.Services.Configure<CosmosDbOptions>(cosmosSection);
var cosmosOptions = cosmosSection.Get<CosmosDbOptions>() ?? new();
var cosmosConfigured =
    !string.IsNullOrWhiteSpace(cosmosOptions.EndpointURI) &&
    !string.IsNullOrWhiteSpace(cosmosOptions.PrimaryKey) &&
    !string.IsNullOrWhiteSpace(cosmosOptions.DatabaseId);

// Core services
builder.Services.AddSingleton<IDiceRoller, DiceRoller>();
builder.Services.AddSingleton<IStatBuilder, StatBuilder>();
builder.Services.AddScoped<ICharacterService, CharacterService>();

// Data layer
builder.Services.AddSingleton<ICharacterRepository>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<FileCharacterRepository>>();
    return new FileCharacterRepository(
        Path.Combine(builder.Environment.ContentRootPath, "CloudDragon.Infrastructure", "Persistence", "Backups"),
        logger);
});

if (cosmosConfigured)
{
    builder.Services.AddSingleton<ICosmosLoader, CosmosLoader>();
    builder.Services.AddSingleton<CosmosContainerValidator>();
}

var app = builder.Build();

// Log backend selection and configuration sanity
if (cosmosConfigured)
{
    app.Logger.LogInformation("Data backend: Cosmos DB (database {DatabaseId})", cosmosOptions.DatabaseId);
}
else if (!string.IsNullOrWhiteSpace(cosmosOptions.EndpointURI) ||
         !string.IsNullOrWhiteSpace(cosmosOptions.PrimaryKey) ||
         !string.IsNullOrWhiteSpace(cosmosOptions.DatabaseId))
{
    app.Logger.LogWarning("Cosmos DB partially configured; running file-backed only. Check EndpointURI, PrimaryKey, and DatabaseId settings.");
}
else
{
    app.Logger.LogInformation("Data backend: file-based repository");
}

// Validate Cosmos containers at startup (logs warnings if missing)
if (cosmosConfigured)
{
    using var scope = app.Services.CreateScope();
    var validator = scope.ServiceProvider.GetRequiredService<CosmosContainerValidator>();
    await validator.ValidateAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
