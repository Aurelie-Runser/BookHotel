# BookHotel — Manuel de Déploiement

# 1. Objectif

Ce document décrit :

- l’installation du projet
- la configuration des variables d’environnement
- le lancement local
- le déploiement automatisé
- les procédures de vérification

---

# 2. Architecture de déploiement

L’application est composée des services suivants :

| Service | Description |
|---|---|
| Frontend | Interface utilisateur Vue.js |
| Backend API | API REST ASP.NET Core |
| Backend Analyses | Service SOAP d’analyses |
| PostgreSQL | Base de données relationnelle |

---

# 3. Ports utilisés

| Service | Port |
|---|---|
| Frontend Vue.js | 5173 |
| Backend API | 5005 |
| Backend Analyses | 5006 |
| PostgreSQL | 5432 |

---

# 4. Variables d’environnement

## Configuration locale

Dupliquer le fichier :

```bash
.env.example
```

et le renommer :

```bash
.env
```

---

## Variables du Projet

| Variable | Description |
|---|---|
| POSTGRES_DB | Nom de la base PostgreSQL |
| POSTGRES_PORT | Port PostgreSQL |
| POSTGRES_USER | Utilisateur PostgreSQL |
| POSTGRES_PASSWORD | Mot de passe PostgreSQL |
| DEFAULT_USER_LASTNAME | Nom administrateur |
| DEFAULT_USER_FIRSTNAME | Prénom administrateur |
| DEFAULT_USER_EMAIL | Email administrateur |
| DEFAULT_USER_PASSWORD | Mot de passe administrateur |
| STRIPE_SECRET_KEY | Clé privée Stripe |
| STRIPE_PUBLISHABLE_KEY | Clé publique Stripe |
| JWT_KEY | Clé JWT |
| JWT_ISSUER | Émetteur JWT |
| JWT_AUDIENCE | Audience JWT |
| VITE_API_URL | URL API backend |

---

## Variables GitLab CI/CD

| Variable | Description |
|---|---|
| SONAR_HOST_URL | URL SonarQube |
| SONAR_TOKEN_BACK | Token Sonar backend |
| SONAR_TOKEN_FRONT | Token Sonar frontend |
| RENDER_DEPLOY_HOOK_API_DEV | Webhook API DEV |
| RENDER_DEPLOY_HOOK_API_PROD | Webhook API PROD |
| RENDER_DEPLOY_HOOK_FRONTEND_DEV | Webhook Frontend DEV |
| RENDER_DEPLOY_HOOK_FRONTEND_PROD | Webhook Frontend PROD |
| RENDER_DEPLOY_HOOK_ANALYSES_DEV | Webhook Analyses DEV |
| RENDER_DEPLOY_HOOK_ANALYSES_PROD | Webhook Analyses PROD |

---

# 5. Installation du projet

## Clonage du dépôt

```bash
git clone https://gitlab.com/ynov9082806/book-hotel.git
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

# 6. Lancement du projet

## Mode développement

Le mode développement permet le hot reload sans reconstruction complète.

```bash
docker compose -f docker-compose-dev.yml up --build
```

---

## Mode production

```bash
docker compose up --build
```

---

# 7. Vérification du fonctionnement

## Vérifier les conteneurs

```bash
docker ps
```

---

## Vérifier les logs

```bash
docker compose logs -f
```

---

## Vérifier l’API

```bash
curl http://localhost:5005/health
```

---

## Vérifier le frontend

Accéder à :

```text
http://localhost:5173
```

---

# 8. Déploiement automatisé

Le projet utilise :

- GitLab CI/CD
- Docker
- Render

---

# 9. Workflow DEV

```text
Feature Branch
    │
    ▼
Merge Request vers dev
    │
    ├── Tests automatisés
    ├── Analyse SonarQube
    ├── Build Docker
    ├── Push Registry GitLab
    ▼
Déploiement automatique DEV
```

---

# 10. Workflow PROD

```text
Branche dev
    │
    ▼
Merge Request vers main
    │
    ├── Tests automatisés
    ├── Analyse SonarQube
    ├── Build Docker
    ├── Push Registry GitLab
    ▼
Déploiement automatique PRODUCTION
```

---

# 11. Sauvegarde PostgreSQL

## Sauvegarde

```bash
pg_dump -U postgres bookhotel > backup.sql
```

---

## Restauration

```bash
psql -U postgres bookhotel < backup.sql
```

---

# 12. Commandes utiles

## Arrêter les conteneurs

```bash
docker compose down
```

---

## Reconstruction complète

```bash
docker compose up --build
```

---

## Suppression des volumes

```bash
docker compose down -v
```

---

## Nettoyage Docker

```bash
docker system prune -a
```

---

# 13. Environnements

## Développement

https://book-hotel-frontend-dev.onrender.com

---

## Production

https://book-hotel-frontend-7xum.onrender.com

> [!NOTE]
> Les liens ne sont plus actifs.
