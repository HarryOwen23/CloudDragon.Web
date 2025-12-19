using Blazored.LocalStorage;
using CloudDragon.Application.Interfaces;
using CloudDragon.Application.Services;
using CloudDragon.Infrastructure.Config;
using CloudDragon.Infrastructure.Persistence;
using CloudDragon.Infrastructure.Services;
using CloudDragon.Web.Components;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// UI + Blazor
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddBlazoredLocalStorage();

// Options
builder.Services.Configure<CosmosDbOptions>(builder.Configuration.GetSection("CosmosDb"));

// Core services
builder.Services.AddSingleton<IDiceRoller, DiceRoller>();
builder.Services.AddSingleton<IStatBuilder, StatBuilder>();
builder.Services.AddScoped<ICharacterService, CharacterService>();

// Data layer
builder.Services.AddSingleton<ICharacterRepository>(sp =>
    new FileCharacterRepository(Path.Combine(builder.Environment.ContentRootPath, "CloudDragon.Infrastructure", "Persistence", "Backups")));
builder.Services.AddSingleton<ICosmosLoader, Cosmos_Loader>();
builder.Services.AddSingleton<CosmosContainerValidator>();

var app = builder.Build();

// Validate Cosmos containers at startup (logs warnings if missing)
using (var scope = app.Services.CreateScope())
{
    var validator = scope.ServiceProvider.GetRequiredService<CosmosContainerValidator>();
    await validator.ValidateAsync();

    var cosmosOptions = scope.ServiceProvider.GetRequiredService<IOptions<CosmosDbOptions>>().Value;
    if (string.IsNullOrWhiteSpace(cosmosOptions.EndpointURI) ||
        string.IsNullOrWhiteSpace(cosmosOptions.PrimaryKey) ||
        string.IsNullOrWhiteSpace(cosmosOptions.DatabaseId))
    {
        throw new InvalidOperationException("CosmosDb configuration is missing required values (EndpointURI, PrimaryKey, DatabaseId).");
    }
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
