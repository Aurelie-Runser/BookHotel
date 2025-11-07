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

L'API sera accessible sur http://localhost:5000

Documentation Swagger : http://localhost:5000/swagger

## Public

Lien de l'api en ligne : https://book-hotel.osc-fr1.scalingo.io/

Lien pour tester l'api : https://book-hotel.osc-fr1.scalingo.io/swagger

Lien du frontend en ligne : https://front-we7m.onrender.com/

## Équipe

Aurélie Runser - Nicolas Klein
