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
├── appsettings.json
└── Dockerfile
docker-compose.yml
```

## Configuration

Dupliquer le fichier `.env.exemple` et renommez le `.env`.
Renseignez les valeurs demandées (sinon l'api ne démarrera pas).

## Lancement

```bash
docker-compose up --build
```

L'API sera accessible sur http://localhost:5005

Documentation Swagger : http://localhost:5005/swagger

## Tests

Pour lancer les tests :

```bash
dotnet test BookHotelApi.Tests.Integration/BookHotelApi.Tests.Integration.csproj
```

Avec plus de détails :
```bash
dotnet test BookHotelApi.Tests.Integration/BookHotelApi.Tests.Integration.csproj --logger "console;verbosity=normal"
```

Pour tester juste une partie :
```bash
dotnet test --filter "FullyQualifiedName~Room"
dotnet test --filter "FullyQualifiedName~Extra"
dotnet test --filter "FullyQualifiedName~Booking"
```

## Public

Lien de l'api en ligne : https://book-hotel.osc-fr1.scalingo.io/

Lien pour tester l'api : https://book-hotel.osc-fr1.scalingo.io/swagger

Lien du frontend en ligne : https://front-we7m.onrender.com/

## Équipe

Aurélie Runser - Nicolas Klein
