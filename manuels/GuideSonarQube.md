# Guide SonarQube — BookHotel

## 1. Présentation

Ce document explique comment :

- installer SonarQube en local
- créer un projet SonarQube
- générer un token
- lancer des analyses frontend et backend

SonarQube permet d’analyser la qualité du code :

- bugs
- vulnérabilités
- code smells
- couverture de tests
- maintenabilité

---

## 2. Prérequis

| Outil | Version recommandée |
|--|--|
| Docker | 29+  |
| Docker Compose | 5+ |
| Node.js | 22+ |
| .NET SDK | 8.0 |

---

## 3. Lancer SonarQube en local

### Démarrer SonarQube

```bash
docker run -d --name sonarqube -p 9000:9000 -v sonarqube_data:/opt/sonarqube/data -v sonarqube_extensions:/opt/sonarqube/extensions -v sonarqube_logs:/opt/sonarqube/logs sonarqube:10.6-community
```

### Accéder à SonarQube

http://localhost:9000

#### Identifiants

|Champ | Valeur |
|--|--|
| Login | admin |
| Password | admin |

---

## 4. Création d’un projet SonarQube

> [!NOTE]
> Comme le frontend et le backend du projet utilise des language différent, 2 projets SonarQube sont nécessaires.

### Étapes

- Aller dans `Projects`
- Cliquer `Create Project`
- Choisir `Local Project`
- Renseigner le nom et le slug du projet
- Choisir `Follows the instance's default`
- Choisir `Locally`
- Paramétrer le token
- Enregistrer le token

---

## 5 Analyser le projet

Veuillez à ce que le container SonarQube tourne durant les analyses.

### Frontend

Dans le dossier `frontend`, dupliquez le fichier `.env.sonar.example`, renommez le `.env.sonar` et renseignez le token du projet SonarQube du frontend.
<br/>
Déplacez-vous dans le dossier `frontend` et si besoin installez les dépendances.

```bash
cd frontend
npm install
```

#### Analysez la couverture des tests (optionnel)

```bash
npm run test -- --coverage
```

#### Lancez l'analyse
```bash
docker run --rm --env-file .env.sonar -v "$(pwd):/usr/src"  -w /usr/src  sonarsource/sonar-scanner-cli
```

L'analyse devrait être visible dans l'interface de SonarQube.

### Backend

Déplacez-vous dans le dossier `backend` et si besoin installez les dépendances.

```bash
cd backend
dotnet restore
```

L'analyse s'effectue en plusieurs étapes.<br/>
Pensez à remplacer `<VOTRE_TOKEN_BACK>` par votre token.

#### Lancer l'analyse

```bash
dotnet sonarscanner begin /k:"Book-Hotel--Backend" /d:sonar.token="<VOTRE_TOKEN_BACK>" /d:sonar.host.url="http://localhost:9000" /d:sonar.cs.opencover.reportsPaths=coverage.xml /d:sonar.exclusions="**/k6/**, **/Migrations/**"
```

#### Analysez le projet

```bash
dotnet build --no-incremental
```

#### Analysez la couverture des tests (optionnel)

```bash
coverlet .\BookHotel.Tests.Units\bin\Debug\net8.0\BookHotel.Tests.Units.dll --target "dotnet" --targetargs "test --no-build" -f json -o coverage-unit.json
coverlet .\BookHotelApi.Tests.Integration\bin\Debug\net8.0\BookHotelApi.Tests.Integration.dll --target "dotnet" --targetargs "test --no-build" -f opencover -o coverage.xml --merge-with coverage-unit.json
```

#### Terminez l'analyse 
```bash
dotnet sonarscanner end /d:sonar.token="<VOTRE_TOKEN_BACK>"
```

L'analyse devrait être visible dans l'interface de SonarQube.

---

## 6. Commandes utiles

### Stop

```bash
docker stop sonarqube
```

### Start

```bash
docker start sonarqube
```

### Remove

```bash
docker rm -f sonarqube
```

### Logs

```bash
docker logs sonarqube
```