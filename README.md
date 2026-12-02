# BookHotel

## Présentation

BookHotel est une application web de réservation de chambres d’hôtel développée avec une architecture moderne basée sur :

- ASP.NET Core 8
- Vue.js 3
- PostgreSQL
- Docker
- GitLab CI/CD

Le projet a été réalisé initialement dans le cadre du module **Web Services** de l’année scolaire 2025/2026 puis repris individuellement afin de valider les blocs RNCP du titre : **Expert(e) en Développement Logiciel — Ynov Campus**

---

# Fonctionnalités principales

L’application permet :

- l’inscription et l’authentification des utilisateurs
- la réservation de chambres
- la réservation d’extras
- l’administration des chambres et extras
- l’affichage de statistiques
- l’exposition de services REST et SOAP

---

# Architecture du projet

```text
Utilisateur
     │
     ▼
Frontend Vue.js
     │
     ▼
Backend API ASP.NET Core
     │
 ┌───┴───────────┐
 │               ▼
 │          Service Analyses ASP.NET Core
 │ ──────────────┴
 ▼
PostgreSQL
```

---

# Stack technique

## Backend

- ASP.NET Core 8
- Entity Framework Core 9
- PostgreSQL
- JWT Bearer Authentication
- BCrypt.Net
- Swagger / OpenAPI
- SoapCore
- Stripe

### Tests backend

- xUnit
- Microsoft.NET.Test.Sdk
- Microsoft.AspNetCore.Mvc.Testing
- TestContainers

---

## Frontend

- Vue.js 3
- TypeScript 5
- Axios
- Chart.js
- Vitest

---

## Infrastructure

- Docker
- Docker Compose
- GitLab CI/CD
- SonarQube
- Render

---

# Structure du projet

```text
book-hotel/
│
├── frontend/                 # Application Vue.js
├── backend/
│   ├── BookHotel.Api/        # API REST principale
│   ├── BookHotel.Analyses/   # Service SOAP d’analyses
│   └── BookHotel.Tests.Units/
│   └── BookHotelApi.Tests.Integration/
│
├── docker-compose.yml
├── docker-compose-dev.yml
└── .gitlab-ci.yml
```

---

# Prérequis techniques

| Outil | Version recommandée |
|---|---|
| Docker | 29+ |
| Docker Compose | 5+ |
| Git | Dernière version stable |
| .NET SDK | 8.0 |
| Node.js | 22+ |
| npm | 11+ |

---

# Installation rapide

## Clonage du dépôt

```bash
git clone https://github.com/Aurelie-Runser/BookHotel.git
cd blocks--book-hotel
```

---

## Installation frontend

```bash
cd frontend
npm install
```

---

## Installation backend

```bash
cd backend
dotnet restore
```

---

# Lancement du projet

## Variables d'enrironements

Dupliquer le fichier `.env.example` présent à la racine du projet et renommer le `.env`.

---

## Mode développement

```bash
docker compose -f docker-compose-dev.yml up --build
```
Swagger n'est disponible qu'avec ce mode.

---

## Mode production

```bash
docker compose up --build
```
Les outils de metrics ne sont disponibles qu'avec ce mode.


### Le Contrat SOAP

Le service **Analyses** et le service **Api** communique via un contrat SOAP, ce qui est fortement typé.\
Le contrat disponible dans le dépot est fonctionnel lorsque le projet est lancé en mode *développement*, ce qui fait qu'en mode *production*, les données des endpoints "analyses" ne sont pas disponibles.

---

# Accès aux services

| Service | URL |
|---|---|
| Frontend local | http://localhost:5173 |
| API local | http://localhost:5005 |
| Swagger | http://localhost:5005/swagger |
| Service Analyses | http://localhost:5006 |
| Jeager | http://localhost:16686 |
| Prometheus | http://localhost:9090/targets |
| Grafana | http://localhost:3000 (login : admin/admin) |

---

# Tests

## Frontend

Coverage actuel : **71.8%**

### Tous les tests

```bash
cd frontend
npm run test
```

### Tests unitaires

```bash
npm run test __tests__/units
```

### Tests composants

```bash
npm run test __tests__/components
```

---

## Backend

Coverage actuel : **68.9%**

### Tous les tests

```bash
cd backend
dotnet test
```

### Tests unitaires

```bash
dotnet test BookHotel.Tests.Units
```

### Tests d’intégration

```bash
dotnet test BookHotelApi.Tests.Integration
```

---

# Environnements

## Développement / Recette

https://book-hotel-frontend-dev.onrender.com

## Production

https://book-hotel-frontend-7xum.onrender.com

> [!NOTE]
> Les liens ne sont plus actifs.

---

# Stripe

Stripe est utilisé comme moyen de payement, en mode `teste` pour ne pas vraiment payer. Voici les informations à renseignez pour réussire la réservation :

| Champ             | Valeur                  |
|-------------------|-------------------------|
| Email             | user@bookhotel.com      |
| Numéro de carte   | 4242 4242 4242 4242     |
| Date d’expiration | 31/27                   |
| CVC               | 111                     |
| Nom sur la carte  | BookHotel               |

---

# Documentation

Les différentes documentations du projet sont disponibles dans le dossier `manuels/` :
- [Manuel de déploiement](/manuels/ManuelDeDeploiement.md)
- [Manuel de mise à jour](/manuels/ManuelDeMiseAJour.md)
- [Manuel d'utilisation](/manuels/ManuelDUtilisation.md)
- [Guide d'analyse SonarQube](/manuels/GuideSonarQube.md)