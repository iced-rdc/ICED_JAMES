# ICED — Site vitrine

Site vitrine responsive de l'équipe ICED (Information, Communication, Engineering & Development), réalisé avec Blazor Web App et .NET 10.

## Positionnement

Ce projet est volontairement un **site public de présentation et de contact**. Il ne contient ni espace d'administration, ni catalogue de téléchargement, ni authentification, ni base de données.

## Membres

- Mpembamoto Kiluba Kenneth — Chef des projets
- Ngoy Kapepula James — Développeur
- Piluka Mwange Tressy — Développeur

## Adresse

Mulungwishi / Mission, Haut-Katanga, République démocratique du Congo.

## Prérequis

- Visual Studio 2022 à jour avec le SDK .NET 10 installé.
- Aucun package NuGet externe n'est nécessaire.

## Démarrage

1. Ouvrir `ICED.sln` dans Visual Studio.
2. Définir `ICED.Web` comme projet de démarrage.
3. Sélectionner le profil HTTPS.
4. Appuyer sur F5.

## Personnalisation obligatoire avant publication

- Ajouter les vraies photos des trois membres dans `wwwroot/images/` et remplacer les portraits typographiques dans `Components/Pages/Home.razor`.
- Renseigner l'adresse e-mail de contact dans `wwwroot/js/iced.js` : Remplacer la première ligne de `wwwroot/js/iced.js` (`window.ICED_CONTACT_EMAIL = '';`) par votre adresse officielle, par exemple `window.ICED_CONTACT_EMAIL = 'contact@votredomaine.com';`.
- Ajouter les vrais liens sociaux et un numéro WhatsApp si l'équipe souhaite les afficher.
- Vérifier la localisation exacte sur la carte avant de publier.

## Images et animations

L'illustration principale est un visuel original généré pour ICED. Les animations reposent sur CSS et JavaScript natif : révélations au défilement, éléments flottants, orbites, effets de survol, menu mobile et mouvement d'ambiance. Le site respecte `prefers-reduced-motion`.

## Formulaire de contact

Le formulaire prépare un e-mail dans l'application de messagerie du visiteur via `mailto:`. Il ne transmet pas les données à un serveur. Il faut configurer l'adresse e-mail de destination avant la mise en ligne.
