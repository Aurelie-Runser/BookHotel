# BookHotel — Manuel d'Utilisation

## 1. Présentation de l’application

BookHotel est une application web de réservation de chambres d’hôtel.

Elle permet aux utilisateurs de :
- créer un compte, se connecter et le gérer
- consulter les chambres disponibles
- effectuer une réservation
- ajouter des options et extras à une réservation
- consulter et gérer leurs réservations

Les résponsables disposent de fonctionnalités supplémentaires :
- gestion des chambres
- gestion des extras
- accès aux statistiques de réservation

Les administrateur disposent de fonctionnalités supplémentaires :
- gestion des rôles des utilisateurs

---

## 2. Accès à l’application

L’application est accessible en ligne à l’adresse suivante : https://book-hotel-frontend-7xum.onrender.com/

> [!NOTE]
> Les liens ne sont plus actifs.

L’application fonctionne sur :
- ordinateur (desktop)
- tablette
- smartphone

Navigateurs recommandés :
- Google Chrome
- Microsoft Edge
- Mozilla Firefox

---

## 3. Création de compte

Pour utiliser l’application, vous devez créer un compte :

1. Cliquer sur `Inscription` présent dans le menu en haut à droite
2. Remplir les informations demandées :
   - prénom
   - nom
   - email
   - mot de passe
3. Valider l’inscription

S'il n'y a pas eu de problème rencontré, vous serez redirigez vers votre profil.

---

## 4. Connexion

1. Cliquer sur `Connexion` présent dans le menu en haut à droite
2. Saisir votre email et mot de passe
3. Valider

En cas d’erreur :
- vérifier les identifiants
- vérifier que le compte existe

---

## 5. Recherche et consultation des chambres

Après connexion :

1. Accéder à la liste des chambres via le bouton `Nos Chambre` présent dans le menu
2. Consulter les détails :
   - prix
   - capacité
   - description
   - qualité
3. Cliquer sur le bouton `Voir plus de détails` si vous voulez avoir plus d'information sur une chambre
---

## 6. Effectuer une réservation

Pour réserver une chambre :

1. Cliquer sur le bouton `Voir plus de détails` de la chambre voulu
2. Cliquer sur le bouton `Réserver cette chambre`
3. Sélectionner les dates de début et fin du séjour via le champs `Dates de séjour` puis cliquez sur `Valider` pour enregistrer vos dates
4. Ajouter des extras (optionnel)
5. Valider la réservation en cliquant sur `Réserver`

Une confirmation est ensuite affichée.

---

## 7. Gestion des réservations

L’utilisateur peut :

- consulter ses réservations
- voir les détails d’une réservation
- annuler une réservation (si autorisé)
- modifier les extras de ses réservations (si autorisé)

via son profil.

Chaque réservation contient :
- dates
- chambre réservée
- extras sélectionnés
- prix total

---

## 8. Paiement (Stripe)

Le paiement est sécurisé via Stripe.

Lors d’une réservation :
1. Vous êtes redirigé vers l’interface de paiement
2. Vous saisissez vos informations bancaires
3. Validation du paiement

Une confirmation est envoyée après succès.

---

## 9. Gestion des extras

Les extras permettent d’ajouter des services supplémentaires à une réservation :

Exemples :
- petit déjeuner
- spa
- services additionnels

Les extras peuvent être sélectionnés :
- pendant la réservation

---

## 10. Espace Responsable

Certaines fonctionnalités sont réservées aux réseponsables et administrateurs.

### Gestion des chambres

Via le bouton `Gérer les Chambres`, ils peuvent :
- ajouter une chambre
- modifier une chambre
- supprimer une chambre

### Gestion des extras

Via le bouton `Gérer les Extras`, ils peuvent :
- ajouter des services
- modifier des services
- supprimer des services

### Statistiques

Via le bouton `Dashboard Analyses`, ils peuvent consulter :
- L'Évolution du Chiffre d'Affaire total de chaque Mois pour l'Année sélectionnée
- Le Nombre de Jour Réservés par Chambre par Mois pour l'Année sélectionnée
- L'Évolution du Nombre d'Extras sélectionné par Mois pour l'Année sélectionnée
- Le Nombre fois qu'un Extra est sélectionné par mois
- Téléchargé toutes ces données au format csv par année

---

## 11. Espace Administrateur

Certaines fonctionnalités sont réservées aux administrateurs.

### Gestion les rôles des utilisateurs

Via le bouton `Gérer les Rôles`, ils peuvent :
- modifier les rôles des utilisateurs (sauf le sien)

---

## 12. Messages et erreurs courantes

| Problème | Cause possible | Solution |
|----------|----------------|----------|
| Connexion impossible | Identifiants incorrects | Vérifier email/mot de passe |
| Chambre indisponible | Dates déjà réservées | Choisir d’autres dates |
| Paiement refusé | Carte invalide | Vérifier les informations bancaires |

---

## 13. Déconnexion

Pour quitter votre session :

1. Cliquer sur le bouton `Mon Compte` présent dans le menu en haut à droite
2. Sélectionner `Déconnecter`

---

## 14. Suppression de compte

Pour supprimer votre compte :

1. Cliquer sur le bouton `Mon Compte` présent dans le menu en haut à droite
2. Sélectionner `Suppression du compte`
3. Cliquer sur le bouton `Oui, poursuivre la suppression` puis sur `Ok`

---

## 15. Assistance

En cas de problème :
- vérifier votre connexion internet
- actualiser la page
- se reconnecter

---

## 16. Remarquess

- Les données sont mises à jour en temps réel
- Les réservations sont instantanées
- Les paiements sont sécurisés
- L’application est responsive (mobile + desktop)