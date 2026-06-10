# FreakyFashion API

A cloud-native REST API built with ASP.NET Core 10, deployed to Azure Container Apps with a fully automated CI/CD pipeline via Azure DevOps.

## Tech Stack
- Backend: ASP.NET Core 10 Web API
- Database ORM: Entity Framework Core
- Authentication: JWT (JSON Web Tokens)
- Containerization: Docker
- Cloud: Azure Container Apps
- CI/CD: Azure DevOps Pipelines (self-hosted agent)
- Monitoring: Azure Application Insights

## Features

- JWT-based authentication and authorization with role support
- RESTful API endpoints following REST conventions
- Entity Framework Core with code-first migrations
- Dockerized application with multi-stage build
- Deployed to Azure Container Apps via automated pipeline
- Application monitoring and logging with Azure Application Insights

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

### Getting Started
## Prerequisites

- .NET 10 SDK
- Docker Desktop
- SQL Server (local or Azure SQL)

## Run locally
- bashgit clone https://github.com/lukamil98/FreakyFashion.git
- cd FreakyFashion
- dotnet restore
- dotnet run

## Run with Docker
- bashdocker build -t freakyfashion .
- docker run -p 8080:8080 freakyfashion
## CI/CD Pipeline
- The project uses Azure DevOps Pipelines with a self-hosted agent to:

1. Build and test the application
2. Build and push Docker image to Azure Container Registry
3. Deploy to Azure Container Apps automatically on push to main branch

## Author
Luka Milanovic – github.com/lukamil98
