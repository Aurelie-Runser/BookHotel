# --------------------------------------------------
# Étape 1 : Build avec SDK complet
# --------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Build argument pour le WSDL
ARG WSDL_URL
RUN echo "BUILD ARG WSDL_URL=$WSDL_URL"

# Copier le fichier projet pour tirer parti du cache
COPY ["BookHotel.Api.csproj", "./"]

# Restaurer les packages NuGet
RUN dotnet restore

# Copier tout le code source
COPY . .

# Générer le WSDL si WSDL_URL est défini
RUN if [ -n "$WSDL_URL" ]; then \
        dotnet tool install --global dotnet-svcutil \
        && export PATH="$PATH:/root/.dotnet/tools" \
        && rm -rf ServiceReference \
        && dotnet-svcutil "$WSDL_URL" -n "*,ServiceReference" -d ServiceReference --noLogo; \
    else \
        echo "WSDL_URL not set, skipping generation"; \
    fi

# Build et publication
RUN dotnet publish -c Release -o /app/publish

# --------------------------------------------------
# Étape 2 : Image runtime légère
# --------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Installation de curl pour le test health
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Copier les fichiers publiés
COPY --from=build /app/publish .

# Entrypoint pour démarrer l'application
ENTRYPOINT ["dotnet", "BookHotel.Api.dll"]