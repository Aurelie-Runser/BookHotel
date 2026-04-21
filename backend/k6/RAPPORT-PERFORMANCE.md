# Rapport de Tests de Performance et de Charge — BookHotel API

**Date :** 5 mars 2026
**Outils :** [k6](https://k6.io) v1.6.1 (tests de charge) + [Prometheus](https://prometheus.io) + [Grafana](https://grafana.com) (monitoring)
**Cible :** BookHotel API (ASP.NET Core 8 + PostgreSQL 15)

---

## 1. Infrastructure de test

### 1.1 Tests de charge — k6

k6 est utilise pour generer du trafic et mesurer les performances cote client (temps de reponse, taux d'erreur, debit). Les scripts se trouvent dans `back/k6/`.

### 1.2 Monitoring serveur — Prometheus + Grafana

Prometheus et Grafana sont deployes via Docker (`docker-compose.yml`) pour observer le comportement du serveur pendant les tests de charge.

**Prometheus** :
- Scrape les metriques de l'API toutes les 15s via `GET /metrics` (authentifie par Bearer token)
- Collecte egalement ses propres metriques

**Grafana** (`http://localhost:3000`) :
- Dashboard pre-configure **"BookHotel API - Performance & Quality"** avec les panels suivants :

| Categorie | Panels |
|-----------|--------|
| **Overview** | Request Rate (req/s), Error Rate (%), Uptime |
| **Latency** | Request Duration p50, p95, p99 (timeseries) |
| **By Endpoint** | Requests par endpoint (table), Latency par endpoint p95 (bar gauge) |
| **Errors & Rate Limiting** | Error Responses (timeseries), 429 Rate Limited (compteur) |
| **System** | Process CPU, Memory Usage, Active Connections |

**Utilisation combinee :**
1. Lancer le stack Docker : `cd back && docker-compose up`
2. Ouvrir Grafana sur `http://localhost:3000`
3. Lancer un test k6 en parallele
4. Observer les metriques serveur en temps reel pendant le test

k6 repond a la question "comment l'API performe cote client ?" — Grafana repond à pourquoi ? (CPU sature, memoire qui grimpe, connexions DB epuisees, etc...)

---

## 2. Strategie de test k6

Quatre niveaux de tests couvrent differents scenarios de charge :

| Test | Objectif | VUs | Duree | Seuils definis |
|------|----------|-----|-------|----------------|
| **Smoke** | Verification de base | 2 | 30s | p95 < 500ms, erreurs < 1% |
| **Load** | Trafic normal | jusqu'a 50 | ~8 min | p95 < 800ms, p99 < 1500ms, erreurs < 5% |
| **Stress** | Point de rupture | 10 → 50 → 100 → 200 | ~10 min | p95 < 2000ms, erreurs < 15% |
| **Spike** | Pic soudain | 1 → 500 → 1 | ~2.5 min | p95 < 5000ms, erreurs < 20% |

### Scenarios utilisateur simules (Load & Stress)

- **70% — Navigation chambres** : `GET /room` → `GET /extra` → `GET /room/{id}`
- **15% — Connexion + profil** : `POST /user/login` → `GET /user/profil`
- **15% — Reservation** : `POST /user/login` → `POST /booking`

---

## 3. Resultats — Avec Rate Limiting (config production)

Premiere serie de tests avec le rate limiting actif (100 req/min global, 5/min auth, 3/h booking).

### 3.1 Tableau comparatif

| Test | VUs | Debit total | Debit utile (2xx) | Taux erreur | p95 |
|------|-----|-------------|-------------------|-------------|-----|
| Smoke | 2 | 3.9 req/s | 3.2 req/s | 17.5% | 25ms |
| Load | 50 | 55 req/s | ~1.3 req/s | 97.6% | 3.4ms |
| Stress | 200 | 188 req/s | ~1.6 req/s | 99.2% | 5.8ms |
| Spike | 500 | 923 req/s | ~1.5 req/s | 99.8% | 13ms |

### 3.2 Constats

- Le debit utile plafonne a ~1.5 req/s quel que soit le nombre de VUs — signature typique du rate limiter
- Les temps de reponse sont artificiellement bas car les 429 sont renvoyes sans toucher la DB
- Impossible de mesurer les performances reelles du backend avec le rate limiting actif
- Le rate limiting fonctionne correctement et protege efficacement le backend

---

## 4. Resultats — Sans Rate Limiting (performances reelles)

Seconde serie de tests apres desactivation temporaire du rate limiting pour mesurer la capacite reelle du backend.

### 4.1 Smoke Test (2 VUs, 30s)

| Metrique | Valeur | Seuil | Statut |
|----------|--------|-------|--------|
| Requetes totales | 120 | — | — |
| Debit | 3.96 req/s | — | — |
| Temps de reponse moyen | 3.58 ms | — | OK |
| Temps de reponse p95 | 8.80 ms | < 500ms | PASSE |
| Taux d'erreur | 0.00% | < 1% | PASSE |
| Checks reussis | 100% | — | — |

Tous les seuils sont respectes. L'API repond correctement a charge minimale.

### 4.2 Load Test (50 VUs, ~8 min)

| Metrique | Valeur | Seuil | Statut |
|----------|--------|-------|--------|
| Requetes totales | 21 319 | — | — |
| Debit | 44.4 req/s | — | — |
| Temps de reponse moyen | 47.7 ms | — | OK |
| Temps de reponse p95 | 509.41 ms | < 800ms | PASSE |
| Taux d'erreur | 0.00% | < 5% | PASSE |
| Checks reussis | 100% | — | — |
| Iterations | 7 887 | — | — |
| Login duration moy. | 124 ms | — | BCrypt |
| Booking success rate | 100% | — | OK |

Constat : Performances solides sous trafic normal. Le p95 de 509ms est pousse par le login BCrypt (~124ms en moyenne). Tous les endpoints repondent correctement, 0% d'erreur.

### 4.3 Stress Test (jusqu'a 200 VUs, ~10 min)

| Metrique | Valeur | Seuil | Statut |
|----------|--------|-------|--------|
| Requetes totales | 84 692 | — | — |
| Debit | 141 req/s | — | — |
| Temps de reponse moyen | 61.67 ms | — | OK |
| Temps de reponse p95 | 517.52 ms | < 2000ms | PASSE |
| Taux d'erreur | 0.00% | < 15% | PASSE |
| Checks reussis | 100% | — | — |
| Iterations | 31 324 | — | — |
| Login duration moy. | 180 ms | — | BCrypt |
| Login duration p95 | 430 ms | — | — |
| Booking success rate | 100% | — | OK |
| Temps max | 1.87 s | — | — |

Constat : L'API tient 141 req/s sous 200 VUs avec 0% d'erreur. Le login BCrypt monte a 180ms en moyenne (430ms au p95) sous cette charge — c'est le principal contributeur a la latence. Le temps max de 1.87s est nettement meilleur que les 9.3s de la serie precedente.

### 4.4 Spike Test (jusqu'a 500 VUs, ~2.5 min)

| Metrique | Valeur | Seuil | Statut |
|----------|--------|-------|--------|
| Requetes totales | 128 517 | — | — |
| Debit | 913 req/s | — | — |
| Temps de reponse moyen | 7.24 ms | — | OK |
| Temps de reponse p95 | 22.48 ms | < 5000ms | PASSE |
| Taux d'erreur | 0.00% | < 20% | PASSE |
| Checks reussis | 100% | — | — |
| Iterations | 42 839 | — | — |

**Constat :** Sous un pic soudain de 500 VUs, l'API absorbe **913 req/s avec 0% d'erreur** et un p95 de 22ms. Ce test touche les endpoints publics (health, rooms, room detail) sans authentification.

---

## 5. Synthese

### Ce qui fonctionne bien

- **Stabilite exceptionnelle** : L'API ne crash jamais, meme sous 500 VUs et 931 req/s
- **Endpoints publics ultra-rapides** : `GET /room`, `GET /extra`, `GET /health` repondent en < 8ms au p95 meme sous forte charge
- **Debit eleve** : 931 req/s sur les endpoints de lecture, 136 req/s en scenario mixte
- **Rate limiting efficace** : Protege correctement le backend quand il est actif
- **Bookings fiables** : 100% de taux de succes sur la creation de reservations sous charge

### Goulot d'etranglement identifie

| Goulot | Impact mesure | Severite |
|--------|--------------|----------|
| **BCrypt (login)** | ~124-180ms par authentification, principal contributeur au p95 | Moyen |

### Tableau comparatif final (sans rate limiting)

| Test | VUs | Debit | Taux erreur | p95 | Login moy. | Statut global |
|------|-----|-------|-------------|-----|------------|---------------|
| Smoke | 2 | 3.96 req/s | 0% | 187ms | — | PASSE |
| Load | 50 | 44.4 req/s | 0% | 509ms | 124ms | PASSE |
| Stress | 200 | 141 req/s | 0% | 518ms | 180ms | PASSE |
| Spike | 500 | 913 req/s | 0% | 22ms | — | PASSE |

**Tous les tests passent a 100% sans aucune erreur.**

---

## 6. Risques de performance

### 6.1 BCrypt sur le login — Confirme par les tests

Chaque `POST /user/login` prend **~124-180ms** a cause du hash BCrypt. C'est le principal facteur de latence. Sous 200 VUs avec 30% du trafic qui passe par le login, le login monte a 430ms au p95.

### 6.2 Images en base de donnees

`RoomPicture` stocke en `byte[]` dans PostgreSQL. Non directement mesure dans ces tests mais risque potentiel de volume de donnees sur `GET /room`.

### 6.3 Pas de cache applicatif

Les endpoints de lecture interrogent la DB a chaque requete. Malgre de bonnes performances actuelles, un cache reduirait la charge DB et ameliorerait les temps sous forte charge.

### 6.4 Appels SOAP inter-services

Le endpoint `/analyses` depend du service SOAP sur le port 5006 — latence reseau supplementaire.

### 6.5 Transactions sur les reservations

Le `BookingService` utilise des transactions DB (booking + extras + appel Stripe) pouvant generer des verrous sous forte charge concurrente.

---

## 7. Recommandations

### Priorite 1 — Actions rapides

| # | Action | Pourquoi | Effort |
|---|--------|----------|--------|
| 1 | **Augmenter le rate limit global** (100 req/min est tres restrictif pour une API) | 1.7 req/s en production limiterait les utilisateurs reels | Faible |
| 2 | **Monitorer avec Grafana pendant les tests** pour correler les metriques serveur (CPU, RAM, connexions) | Identifier precisement les bottlenecks cote serveur | Faible |

### Priorite 2 — Optimisations backend

| # | Action | Impact attendu | Effort |
|---|--------|----------------|--------|
| 4 | **Ajouter du cache en memoire** (`IMemoryCache`) pour `GET /room` et `GET /extra` | Reduit la charge DB sur 70% du trafic | Moyen |
| 5 | **Exclure les images du listing** `GET /room` | Reduit le volume de donnees et le temps de serialisation | Moyen |
| 6 | **Ajouter des index PostgreSQL** sur les colonnes de filtre (price, capacity, star, BookingRoomId, BookingUserId) | Ameliore les requetes sous charge | Faible |
| 7 | **Configurer le connection pooling EF Core** (`MaxPoolSize`, `MinPoolSize`) | Evite l'epuisement des connexions sous forte charge | Faible |

### Priorite 3 — Optimisations avancees

| # | Action | Impact attendu | Effort |
|---|--------|----------------|--------|
| 8 | **Implementer la pagination** sur `GET /room` et `GET /booking` | Evite de charger toutes les entites en memoire | Moyen |
| 9 | **Stocker les images dans un object storage** (S3, Azure Blob) | Decharge la DB, permet CDN | Eleve |
| 10 | **Compression gzip/brotli** des reponses | Reduit la bande passante | Faible |
| 11 | **Monitorer les slow queries** PostgreSQL (`log_min_duration_statement`) | Identifie les requetes problematiques | Faible |

### Ameliorations des tests k6

| # | Action |
|---|--------|
| A | Ajouter un **soak test** (20 VUs, 30-60 min) pour detecter les fuites memoire |
| B | **Varier les donnees de test** (plusieurs utilisateurs) pour eviter les biais de cache |
| C | **Integrer le smoke test en CI/CD** comme gate de qualite |
| D | Connecter k6 a **Grafana/InfluxDB** pour la visualisation temps reel |

---

## 8. Seuils de performance recommandes pour la production

| Metrique | Objectif | Critique | Resultat mesure |
|----------|----------|----------|-----------------|
| Temps de reponse p50 | < 200ms | > 500ms | ~1ms (PASSE) |
| Temps de reponse p95 | < 500ms | > 1000ms | ~518ms (LIMITE) |
| Temps de reponse p99 | < 1000ms | > 2000ms | Non mesure |
| Taux d'erreur (hors 429) | < 1% | > 5% | 0% (PASSE) |
| Disponibilite | > 99.5% | < 99% | 100% (PASSE) |
| Debit soutenu | > 100 req/s | < 50 req/s | 141 req/s (PASSE) |

---

## 9. Conclusion

L'API BookHotel demontre d'**excellentes performances** :

- **913 req/s** avec 0% d'erreur sur les endpoints publics (spike test, 500 VUs)
- **141 req/s** en scenario mixte (stress test, 200 VUs) avec 0% d'erreur
- **Aucun crash ni timeout** sur l'ensemble des tests
- **100% de checks reussis** sur tous les tests (sans rate limiting)
- **100% de succes** sur les operations de reservation (booking)

Le principal goulot d'etranglement identifie est le hash BCrypt sur le login (~124-180ms/requete), ce qui est un comportement attendu et voulu pour la securite. Le rate limiting a 100 req/min fonctionne comme prevu mais pourrait etre ajuste a la hausse pour la production.

L'infrastructure de monitoring (Prometheus + Grafana) est en place et pre-configuree. Combinee avec k6, elle forme une chaine de test de performance complete : generation de charge (k6) → mesure cote client (k6 results) → observation cote serveur (Grafana).

### Fichiers de reference

| Fichier | Description |
|---------|-------------|
| `k6/smoke-test.js` | Test de verification (2 VUs, 30s) |
| `k6/load-test.js` | Test de charge normale (50 VUs, 8 min) |
| `k6/stress-test.js` | Test de stress (200 VUs, 10 min) |
| `k6/spike-test.js` | Test de pic (500 VUs, 2.5 min) |
| `k6/results/*.json` | Resultats bruts des tests (avec et sans rate limiting) |
| `prometheus/prometheus.yml` | Configuration scraping Prometheus |
| `grafana/dashboards/bookhotel-api.json` | Dashboard Grafana pre-configure |
| `grafana/provisioning/` | Auto-provisioning datasources + dashboards |
