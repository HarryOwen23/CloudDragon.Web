using Blazored.LocalStorage;
using CloudDragon.Application.Interfaces;
using CloudDragon.Application.Services;
using CloudDragon.Infrastructure.Config;
using CloudDragon.Infrastructure.Persistence;
using CloudDragon.Infrastructure.Services;
using CloudDragon.Web.Components;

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
    new FileCharacterRepository(Path.Combine(builder.Environment.ContentRootPath, "CloudDragon.Infrastructure", "Persistence", "Backups")));

if (cosmosConfigured)
{
    builder.Services.AddSingleton<ICosmosLoader, Cosmos_Loader>();
    builder.Services.AddSingleton<CosmosContainerValidator>();
}

var app = builder.Build();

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
