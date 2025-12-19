# CloudDragon Character Builder

Blazor Server app for building D&D characters manually or with a prompt-based generator. It can read rules data from Cosmos DB (2014 resources) and falls back to local backup files so you can run offline.

## Features
- Manual character creator with stats, equipment, languages, and notes.
- Prompt-based generator with simple stat rolling.
- Cosmos-backed reference data (classes, subclasses, spells, backgrounds, gear) with file fallback.

## Prerequisites
- .NET 8 SDK
- Optional: Azure Cosmos DB populated with 2014 rule data. If absent, the app uses backups under `CloudDragon.Infrastructure/Persistence/Backups`.

## Run the app
```bash
# from repo root
dotnet build CloudDragon.CharacterBuilder.sln
dotnet run --project CloudDragon.Web
```
Then browse to `https://localhost:5001` (or the URL shown in console).

## Configuration
Set via environment variables or `appsettings.Development.json`:
- `CosmosDb:EndpointURI`
- `CosmosDb:PrimaryKey`
- `CosmosDb:DatabaseId`
- `CosmosDb:Containers` (JSON mapping of container names, e.g., Classes, Spells, Equipment, Backgrounds)

If Cosmos isn’t available, the file repository is used automatically.

## Project layout
- `CloudDragon.Web` – Blazor Server UI.
- `CloudDragon.Application` – DTOs, interfaces, generators, helpers.
- `CloudDragon.Infrastructure` – Cosmos loader, file repository, validators.
- `CloudDragon.Tests` – Unit tests (stat builders/generators, DTO sanity).

## Security & data safety
- File repository sanitizes paths; backups live outside web root.
- Use the parameterized Cosmos helper (`RunQueryAsync` with parameters) instead of string concatenation.
- Cosmos config fails fast if required values are missing.
- Manual creator validates required fields and stat ranges; add more checks as needed.

## Contributing
Issues/PRs welcome for data loading, UI polish, or generator quality. Keep changes readable and in ASCII.***
