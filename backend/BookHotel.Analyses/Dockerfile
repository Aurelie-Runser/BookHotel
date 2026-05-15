# Étape 1 : Image de base légère pour exécuter l’application
# On utilise l’image runtime .NET (sans SDK) — plus légère, idéale pour la production
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base

# Définit le répertoire de travail à l’intérieur du conteneur
WORKDIR /app

# Installation de curl pour le test health
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Étape 2 : Image de build (avec le SDK complet)
# On utilise ici le SDK .NET pour compiler et publier le projet
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

# Définit le répertoire de travail pour la compilation
WORKDIR /src

# Copie uniquement le fichier projet (.csproj) pour tirer parti du cache Docker
COPY ["BookHotel.Analyses.csproj", "./"]

# Restaure les dépendances NuGet
RUN dotnet restore

# Copie le reste des fichiers du projet (code source, configuration, etc.)
COPY . .

# Compile le projet en mode Release et met les fichiers compilés dans /app/build
RUN dotnet build -c Release -o /app/build


# Étape 3 : Publication du projet
# Cette étape crée les fichiers optimisés et prêts à être exécutés
FROM build AS publish

# Publie l’application en mode Release dans /app/publish
RUN dotnet publish -c Release -o /app/publish


# Étape 4 : Image finale (runtime uniquement)
# On revient sur l’image runtime ASP.NET Core, plus légère
FROM base AS final

# Définit le répertoire de travail final dans le conteneur
WORKDIR /app

# Création utilisateur non-root
RUN useradd -m appuser

# Copie les fichiers publiés depuis l’étape précédente dans cette image finale
COPY --from=publish /app/publish .

# Donner les permissions
RUN chown -R appuser:appuser /app
# Utilisateur non-root
USER appuser

# Commande d’entrée : lance ton application .NET
ENTRYPOINT ["dotnet", "BookHotel.Analyses.dll"]
