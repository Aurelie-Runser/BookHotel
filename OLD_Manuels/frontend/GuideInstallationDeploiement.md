# BookHotel - Frontend

***Frontend du projet BookHotel***

BookHotel est un site de réservation de chambre d'hotel, avec une partie Administrateur pour gérer ces chambres, ainsi qu'une partie Analyse qui affiche des graphique du suivit de l'hotel.

## Stack Technique

### Technologies utilisées

- Vue.js v3
- TypeScript v5
- Axios v1
- Chartjs v5
- Vitest v3

### Environnement

- Node.js v20 minimum 
- Git
- Docker v4

## Structure

Le projet suit une architecture inspirée de la Clean Architecture :

```
src/
├── __tests__/
├── application/    core de vue : pages, composants, router, style, fonctionnalités propre au frontend
├── domain/         Models et Service permettand de communiquer avec le backend
├── infrastructure/ Fonctionnalités générales, en lient avec le frontend et le backend
.env.exemple
Dockerfile
docker-compose.yml
```

## Récupération

```bash
git clone https://gitlab.com/bookhotel1/front
cd front
```

## Installation

### Installer les dépendances

```bash
npm install
```

### Configurer

Dupliquer le fichier `.env.example` et renommez le `.env`.
Renseignez les valeurs demandées.

| Variable | Description |
|----------|-------------|
| VITE_API_URL | URL du backend BookHotel, du service Api |

## Lancement Local

Docker est nécessaire pour le développement local afin de garantir la bonne communication avec BookHotel - Backend.

```bash
docker-compose up --build
```

Le frontend sera accessible sur http://localhost:5173

> [!IMPORTANT]
> Dans l’intérêt du bon fonctionnement du Frontend de BookHotel, assurez-vous d'avoir accès et lancé au préalable le backend du projet.

## Tests

Lancer tous les tests :
```bash
npx vitest run 
```

Lancer seulement les tests unitaire :
```bash
npx vitest run __tests__/units
```

Lancer seulement les tests de composants :
```bash
npx vitest run __tests__/components
```
> [!NOTE]
> A chaque *merge request* tous les tests sont joués automatiquement, bloquant le merge s'ils échouent.


## Déploiement

Le déploiement de BookHotel - Frontend s'effectue via [Gitlab](https://gitlab.com/) et [Render](https://render.com/).
Render permet de déployer la branche ***main*** du projet après une validation humaine. Il est conseillé d'attendre la fin du merge et la réussite de la pipeline.

> [!NOTE]
> Un déploiement continue n'a pas pue être mise en place entièrement en raison de la différence de déploiement entre le frontend et le backend. Les deux dépôts doivent être à la même version, ce qui ne peut actuellement pas être vérifié automatiquement.

Sur Render, un projet est associé au repos de BookHotel - Frontend, et à sa branche ***main***.\
Renseignez les variables d'environnements nécessaire.\
La commande de build est `npm install; npm run build` et le dossier publier est **./dist**.\
Le déploiement automatique a été désactivé.

Pour déployer la dernière version, où une autre, cliquer sur le bouton ***Manual Deploy*** et selectionnez l'option voulu : déployer le dernier commit, un commit spécifique ou juste vider le cache et redéployer la même version.


## Public

Lien du frontend en ligne : https://front-we7m.onrender.com/

Lien de l'api en ligne (en raison de l'utilisation d'un plan gratuit, le service peut mettre jusqu'à 1 minute à se lancer) : https://back-fhyu.onrender.com/

Repos GitLab du Frontend : https://gitlab.com/bookhotel1/front
Repos GitLab du Backend : https://gitlab.com/bookhotel1/back

## Équipe

Aurélie Runser - Nicolas Klein - Patrick Namegni
