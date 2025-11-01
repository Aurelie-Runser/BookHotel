# Image SDK pour le développement
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS dev

WORKDIR /app

# Copier le projet
COPY . .

# Installer les dépendances NuGet
RUN dotnet restore

# Exposer le port pour le front ou postman
EXPOSE 5000

# Hot reload en développement
ENTRYPOINT ["dotnet", "watch", "run", "--urls", "http://0.0.0.0:5000"]
