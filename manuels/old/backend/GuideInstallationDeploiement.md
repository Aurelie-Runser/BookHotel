# BookHotel - Backend

***Backend du projet BookHotel***

BookHotel est un site de réservation de chambre d'hotel, avec une partie Administrateur pour gérer ces chambres, ainsi qu'une partie Analyse qui affiche des graphique du suivit de l'hotel.

## Stack Technique

### Technologies utilisées

- ASP.NET Core 8
- Entity Framework Core 9
- PostgreSQL
- JWT Bearer Authentication
- BCrypt.Net
- Swagger / OpenAPI
- OpenTelemetry
- Prometheus
- SOAP (SoapCore)
- Tests automatisés :
    - xUnit pour les tests unitaires et d’intégration
    - Microsoft.NET.Test.Sdk
    - Microsoft.AspNetCore.Mvc.Testing pour tests d’intégration de l’API
    - TestContainers pour exécuter PostgreSQL et autres dépendances dans Docker

### Environnement requis

- .NET SDK 8.0+
- PostgreSQL 15
- Docker & Docker Compose
- Git

## Structure

Le projet expose deux services SOAP distincts : **Api** et **Analyses**.\
Chaqu'un suit une architecture N-tier :

```
BookHotel.Analyses/
├── Data/
├── Init/
├── Middlewares/
├── Models/
├── Repository/
├── Responses/
├── Services/
├── SoapContrats/
├── SoapServices/
├── Dockerfile
├── Program.cs

BookHotel.Api/
├── Controlles/
├── Data/
├── DTOs/
├── Init/
├── Middlewares/
├── Migrations/
├── Models/
├── Repository/
├── Responses/
├── ServiceReference/
├── Services/
├── Utils/
├── Dockerfile
├── Program.cs

BookHotelApi.Tests.Integration/
├── helpers/

.env.exemple
Dockerfile
gitlab-ci.yml
docker-compose.yml
```

Les deux services communiquent via des **contrats SOAP (WSDL/XSD)** et échangent des messages XML.

## Récupération

```bash
git clone https://gitlab.com/bookhotel1/back
cd back
```

## Installation

### Installer les dépendances

```bash
dotnet install
```

### Configurer

Dupliquer les fichier `.env.example` et renommez les `.env`. Ces variables sont communes aux deux service et la base de données.

| Variable | Description |
|----------|-------------|
| VITE_API_URL | URL du backend BookHotel, du service Api |
| POSTGRES_DB | Nom de la Base de Données |
| POSTGRES_PORT | Port de la Base de Données |
| POSTGRES_USER | Nom de l'utilisateur de la Base de Données |
| POSTGRES_PASSWORD | Mot de passe de la Base de Données |
| PROMETHEUS_KEY | Clé pour permettre à prometheus d'accéder aux metrics |
| JWT_ISSUER | Nom du service qui émet le token |
| JWT_AUDIENCE | Url du service qui émet le token (le service Api) |
| JWT_KEY | Clé secrète du token, une clé HS256 |
| DEFAULT_USER_LASTNAME | Nom de l'utilisateur par défaut |
| DEFAULT_USER_FIRSTNAME | Prénom de l'utilisateur par défaut |
| DEFAULT_USER_EMAIL | Email de l'utilisateur par défaut |
| DEFAULT_USER_PASSWORD | Mot de passe de l'utilisateur par défaut |
| STRIPE_SECRET_KEY | Clé privée utilisée par le serveur pour communiquer avec l’API Stripe (créer un paiement, gérer les abonnements, etc.). Elle ne doit jamais être exposée côté client. |
| STRIPE_PUBLISHABLE_KEY | Clé publique utilisée côté client (frontend) pour initialiser Stripe et permettre la collecte sécurisée des informations de paiement. Elle peut être exposée publiquement. |


Des variables sont aussi présentes dans les `docker-compoes` et uniques à chaque service qui sera nécessaire de définir sur l'hébergeur final.

#### Pour le service Api
| Variable | Description |
|----------|-------------|
| FRONTEND_URL | URL du frontend BookHotel |
| BACKEND_ANALYSES_URL | URL du service Analyses |
| WSDL_URL | URL du service Analyses + "/AnalysesService.svc?wsdl" |

#### Pour le service Analyses
| Variable | Description |
|----------|-------------|
| BACKEND_API_URL | URL du service Api |


## Lancement Local

Docker est nécessaire pour le développement local afin de garantir la bonne communication avec BookHotel - Frontend.\
Deux mode sont prévus : le mode *normal* et le mode *dev*.
La seul différence est que le 2ème perme d'accéder à swagger et ne lance pas les outils de monitoring.

#### Lancer le Mode Normal
```bash
docker-compose up --build
```

#### Lancer le Mode Dev
```bash
docker-compose -f docker-compose-dev.yml up --build
```

Le service book-hotel--db sera accessible sur http://localhost:{la valeur que vous avez mis à POSTGRES_PORT}
Le service book-hotel--api sera accessible sur http://localhost:5005
Le service book-hotel--analyses sera accessible sur http://localhost:5006
Le service book-hotel--prometheus sera accessible sur http://localhost:9090
Le service book-hotel--grafana sera accessible sur http://localhost:3000

> [!NOTE]
> Le Dockerfile utilisé pour le mode de développement du service **Api** n’est pas `Dockerfile.prod`.
> En effet, ce dernier récupère également le contrat SOAP du service **Analyses** et effectue des opérations supplémentaires à chaque lancement.  
> Pour le développement local, ces étapes ne sont pas nécessaires, ce qui permet de démarrer le service plus rapidement sans recréer les fichiers du contrat à chaque exécution.

#### Récupérer le Contrat SOAP
Lorsque vous modifiez le service **Analyses**, vous devez regénérer le contrat SOAP, pour que les appels du service **Api** vers l'autre service continuent de fonctionner.\
Pour cela, commencez par supprimer le dossier *ServiceReference* présent dans *BookHotel.Api*.\
Ensuite, lancez uniquement le container *book-hotel--back--analyses*.\
Enfin, dans le terminal, placez vous dans le dossier *BookHotel.Api* et tappez la commande suivante :

```bash
cd BookHotel.Api
dotnet-svcutil "http://localhost:5006/AnalysesService.svc?wsdl" -n "*,ServiceReference" -d ServiceReference --noLogo;
```

Si vous avez modifié le port du service **Analyses**, ajuster la commande en conséquence.\
Le dossier *ServiceReference* doit avoir été recréé et les requêtes entre les 2 services fonctionnels.

> [!NOTE]
> Ceci est fait automatiquement en production grâce à `Dockerfile.prod` si le service *book-hotel--back--analyses* est en ligne.

## Tests

Les tests utilises Docker, verifiez bien que Docker est lancé avant de les executés.\
Une base de données est créés à la volé pour chaque fichier de test afin d'améliorer l'isolement de chaque tests.

```bash
dotnet test
```

Avec plus de détails :
```bash
dotnet test --logger "console;verbosity=normal"
```

Vous pouvez également tester juste une entité ou jouer un test précis avec son nom :
```bash
dotnet test --filter "FullyQualifiedName~BookingTests"
dotnet test --filter "FullyQualifiedName~RoomTests"
dotnet test --filter "FullyQualifiedName~ExtraTests"
dotnet test --filter "FullyQualifiedName~BookingTests"
dotnet test --filter "FullyQualifiedName~TestAddBookingWithExtras"
```

> [!NOTE]
> A chaque *merge request* tous les tests sont joués automatiquement, bloquant le merge s'ils échouent.

### Tests de performance et de charge (k6)

Les scripts de tests de performance se trouvent dans `k6/`. Prérequis : installer k6 (`brew install k6`) et avoir l'API en cours d'exécution.

```bash
# Smoke test (vérification de base, 2 VUs, 30s)
k6 run k6/smoke-test.js

# Load test (trafic normal, 50 VUs, ~8 min)
k6 run k6/load-test.js

# Stress test (point de rupture, 200 VUs, ~10 min)
k6 run k6/stress-test.js

# Spike test (pic soudain, 500 VUs, ~2.5 min)
k6 run k6/spike-test.js
```

Les résultats JSON sont sauvegardés dans `k6/results/`. Le rapport complet avec analyses et recommandations se trouve dans [`k6/RAPPORT-PERFORMANCE.md`](k6/RAPPORT-PERFORMANCE.md).


## Déploiement

Le déploiement de BookHotel - Backend s'effectue via [Gitlab](https://gitlab.com/) et [Render](https://render.com/).
Render permet de déployer la branche ***main*** du projet après une validation humaine. Il est conseillé d'attendre la fin du merge et la réussite de la pipeline.

> [!NOTE]
> Un déploiement continue n'a pas pue être mise en place entièrement en raison de la différence de déploiement entre le frontend et le backend. Les deux dépôts doivent être à la même version, ce qui ne peut actuellement pas être vérifié automatiquement.

Sur Render, un projet est associé à chaque service de BookHotel - Backend, sur la branche ***main*** :
- ***book-hotel-db*** : est une instance Postrges SQL pour la base de donnée.
- ***book-hotel-back*** : est une instance Docker qui déploie le service API
- ***Analayses*** : est une instance Docker qui déploie le service Analyses

Renseignez les variables d'environnements nécessaire pour chaque service.\

Pour le service APi : 
- le contexte est : ***./BookHotel.Api***
- le Dockerfile utilisé est : ***./BookHotel.Api/Dockerfile.prod***

Pour le service Analyses : 
- le contexte est : ***./BookHotel.Analyses***
- le Dockerfile utilisé est : ***./BookHotel.Analyses/Dockerfile***

Le déploiement automatique a été désactivé.

Pour déployer la dernière version de chaque service, où une autre, cliquer sur le bouton ***Manual Deploy*** et selectionnez l'option voulu : déployer le dernier commit, un commit spécifique ou juste vider le cache et redéployer la même version.