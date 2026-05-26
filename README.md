# FreakyFashion API

ASP.NET Core 8 Web API för e-handelssajten Freaky Fashion.

## Tekniker
- ASP.NET Core 8
- Entity Framework Core 8 (SQL Server)
- Azure App Service (hosting)
- Azure SQL Database
- Azure Pipelines (CI/CD)

## Endpoints

### Produkter
| Metod | URL | Beskrivning |
|-------|-----|-------------|
| GET | /api/products | Hämta alla produkter |
| GET | /api/products/{id} | Hämta produkt med ID |
| GET | /api/products?slug={slug} | Hämta produkt med URL-slug |
| POST | /api/products | Skapa ny produkt |
| DELETE | /api/products/{id} | Radera produkt |

### Kategorier
| Metod | URL | Beskrivning |
|-------|-----|-------------|
| GET | /api/categories | Hämta alla kategorier |
| GET | /api/categories/{id} | Hämta kategori med ID |
| GET | /api/categories?slug={slug} | Hämta kategori med URL-slug |
| POST | /api/categories | Skapa ny kategori |
| DELETE | /api/categories/{id} | Radera kategori |

## Kom igång lokalt

1. Uppdatera connection string i `appsettings.json`
2. Kör `dotnet ef database update` (eller låt appen migrera automatiskt vid start)
3. Kör `dotnet run`

## Azure Deploy

Se `azure-pipelines.yml` för CI/CD-konfiguration.
Uppdatera variablerna `azureSubscription`, `appServiceName` och `resourceGroupName`.
