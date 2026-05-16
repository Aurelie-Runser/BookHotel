# BookHotel — Manuel de Mise à Jour

## 1. Présentation

Ce document décrit la procédure de mise à jour de l’application BookHotel.

Il permet :

- d’assurer la continuité de service
- de standardiser les procédures techniques
- de garantir la traçabilité des évolutions
- de réduire les risques lors des déploiements
- de faciliter les futures maintenances

Les mises à jour concernent :

- le frontend Vue.js
- les services backend ASP.NET Core
- la base de données PostgreSQL
- l’infrastructure Docker
- les pipelines GitLab CI/CD

<br/>
<br/>

# 2. Types de mises à jour

## Mise à jour corrective

Corrige :

- des bugs
- des problèmes de sécurité
- des erreurs de fonctionnement

Exemple :

- correction d’une route API
- correction d’un problème d’authentification
- correction d’un affichage frontend

<br/>

## Mise à jour évolutive

Ajoute :

- de nouvelles fonctionnalités
- des améliorations ergonomiques
- de nouveaux services

Exemple :

- ajout d’un tableau de statistiques
- ajout d’une nouvelle API SOAP

<br/>

## Mise à jour technique

Concerne :

- les dépendances
- Docker
- la configuration
- les optimisations
- la sécurité

Exemple :

- mise à jour PostgreSQL
- optimisation des images Docker

<br/>
<br/>

# 3. Workflow de mise à jour

## Cycle de développement

```text
Développement
    │
    ▼
Tests locaux
    │
    ▼
Merge Request vers dev
    │
    ▼
Pipeline GitLab CI/CD
    │
    ├── Tests automatisés
    ├── Analyse SonarQube
    ├── Build Docker
    ├── Push registre GitLab
    ▼
Déploiement DEV / RECETTE
    │
    ▼
Validation recette
    │
    ▼
Merge vers main
    │
    ▼
Déploiement PRODUCTION
```

<br/>
<br/>

# 4. Préparation avant mise à jour

Avant toute mise à jour :

- vérifier l’état des services
- vérifier les logs applicatifs
- effectuer une sauvegarde de la base de données
- vérifier les variables d’environnement
- vérifier l’espace disque disponible
- vérifier les pipelines GitLab

<br/>
<br/>

# 5. Sauvegarde avant mise à jour

## Sauvegarde PostgreSQL

```bash
pg_dump -U postgres bookhotel > backup.sql
```

## Sauvegarde Docker Volumes

```bash
docker run --rm \
  -v bookhotel_postgres_data:/volume \
  -v $(pwd):/backup \
  alpine \
  tar czf /backup/postgres-volume-backup.tar.gz /volume
```

<br/>
<br/>

# 6. Procédure de mise à jour en développement

## Étape 1 — Récupération des modifications

```bash
git pull origin dev
```

<br/>

## Étape 2 — Reconstruction des conteneurs

```bash
docker compose -f docker-compose-dev.yml up --build
```

<br/>

## Étape 3 — Vérification des logs

```bash
docker compose logs -f
```

<br/>

## Étape 4 — Vérification fonctionnelle

Contrôler :

- le frontend (http://localhost:5173)
- l’API (http://localhost:5005)
- les endpoints Swagger (http://localhost:5005/swagger)
- les endpoints SOAP (http://localhost:5006)
- la connexion à PostgreSQL

<br/>
<br/>

# 7. Procédure de mise à jour en production

## Étape 1 — Merge vers `main`

La mise à jour en production démarre après validation de la recette et fusion de la branche `dev` vers `main`.

<br/>

## Étape 2 — Déclenchement de la pipeline

GitLab CI/CD exécute automatiquement :

- les tests automatisés
- les analyses SonarQube
- le build Docker
- le push des images
- le déploiement Render

<br/>

## Étape 3 — Déploiement automatique

Render déploie automatiquement les images des services :

- frontend
- backend API
- backend analyses

<br/>

## Étape 4 — Vérifications post-déploiement

Contrôler :

- l’accessibilité des services
- les logs Render
- les logs Docker
- les endpoints `/health`
- le fonctionnement des réservations
- l’authentification JWT

<br/>
<br/>

# 8. Mise à jour des dépendances

## Frontend

### Vérifier les dépendances obsolètes

```bash
npm outdated
```

### Mettre à jour les dépendances

```bash
npm update
```

<br/>

## Backend

### Vérifier les packages NuGet

```bash
dotnet list package --outdated
```

### Mettre à jour les packages

```bash
dotnet restore
```

<br/>
<br/>

# 9. Mise à jour de la base de données

## Génération d’une migration

```bash
dotnet ef migrations add <NomMigration>
```

## Application des migrations

Les migrations sont automatiquement effectués après redémarage du projet via docker-compose.

## Vérification

Contrôler :

- la présence des nouvelles tables
- les nouvelles colonnes
- les contraintes SQL
- les données existantes

<br/>
<br/>

# 10. Mise à jour des variables d’environnement

En cas d’ajout de nouvelles variables :

1. mettre à jour `.env.example`
2. mettre à jour la documentation
3. configurer les variables Render
4. configurer les variables GitLab CI/CD
5. redémarrer les services concernés

<br/>
<br/>

# 11. Procédure de rollback

En cas d’échec de mise à jour :

## Étape 1 — Identifier la version stable

Identifier :

- le dernier commit stable
- la dernière image Docker stable
- la dernière sauvegarde PostgreSQL

## Étape 2 — Restaurer la version précédente

```bash
git checkout <commit>
```

## Étape 3 — Reconstruction

```bash
docker compose up --build
```

## Étape 4 — Restaurer la base de données

```bash
psql -U postgres bookhotel < backup.sql
```

<br/>
<br/>

# 12. Vérifications après mise à jour

Après chaque mise à jour :

| Vérification | Description |
|---|---|
| Frontend | Vérifier l’affichage et la navigation |
| API REST | Vérifier les endpoints |
| SOAP | Vérifier les services SOAP |
| PostgreSQL | Vérifier les données |
| JWT | Vérifier l’authentification |
| Stripe | Vérifier que l'api Stripe est toujours fonctionnel |
| Logs | Vérifier les erreurs éventuelles |

<br/>
<br/>

# 13. Gestion des incidents

En cas d’incident :

1. consulter les logs
2. identifier le service concerné
3. vérifier les variables d’environnement
4. vérifier les migrations
5. effectuer un rollback si nécessaire
6. documenter l’incident

<br/>
<br/>

# 14. Bonnes pratiques

Les règles suivantes doivent être respectées :

- toujours tester en environnement DEV avant PROD
- ne jamais modifier directement la production
- effectuer une sauvegarde avant chaque mise à jour
- documenter les changements importants
- maintenir les dépendances à jour
- surveiller les analyses SonarQube

<br/>
<br/>

# 15. Maintenance préventive

Les opérations suivantes doivent être réalisées régulièrement :

| Action | Fréquence |
|---|---|
| Mise à jour dépendances | Mensuelle |
| Sauvegarde PostgreSQL | Quotidienne |
| Vérification logs | Hebdomadaire |
| Vérification sécurité | Mensuelle |
| Nettoyage Docker | Mensuelle |

<br/>
<br/>

# 16. Supervision et monitoring

Le projet utilise :

| Outil | Utilisation |
|---|---|
| Docker Logs | Journalisation |
| SonarQube | Analyse qualité et sécurité |

<br/>
<br/>

# 17. Sécurité lors des mises à jour

Les points suivants doivent être respectés :

- utiliser HTTPS en production
- ne jamais exposer les clés JWT
- ne jamais versionner les fichiers `.env`
- limiter les accès administrateurs
- vérifier les dépendances vulnérables
- exécuter les conteneurs avec un utilisateur non-root

<br/>
<br/>

# 18. Conclusion

Le processus de mise à jour de BookHotel repose sur :

- Docker
- GitLab CI/CD
- Render
- PostgreSQL
- SonarQube
- des tests automatisés

Cette procédure permet :

- de sécuriser les déploiements
- de limiter les interruptions
- de garantir la stabilité de l’application
- de faciliter les futures évolutions techniques