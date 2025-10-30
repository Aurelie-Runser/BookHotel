# BookHotel - Backend

API REST pour le projet BookHotel développée avec ASP.NET Core.

## Tech Stack

- ASP.NET Core 8.0
- PostgreSQL
- Entity Framework Core
- Docker

## Structure

```
BookHotel.Api/
├── Controllers/
├── Models/
├── DTOs/
├── Data/
├── Services/
├── Middleware/
└── appsettings.json
```

## Configuration

Modifier `appsettings.json` avec vos paramètres de connexion PostgreSQL.

## Lancement

```bash
dotnet restore
dotnet run
```

Ou avec Docker :

```bash
docker-compose up
```

L'API sera accessible sur http://localhost:5000

Documentation Swagger : http://localhost:5000/swagger

## Équipe

Aurélie Runser - Carla Waha - Nicolas Klein
