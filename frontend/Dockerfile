# Etape 1 : build

# image utilisée pour builder le projet
FROM node:22-alpine AS build-stage

# répertoire de travail à l’intérieur du conteneur
WORKDIR /app

# transfert des variables d'environnements
ARG VITE_API_URL
ENV VITE_API_URL=${VITE_API_URL}

# copie les fichiers de configuration du projet et installe les dépendances
COPY package.json package-lock.json ./
RUN npm ci --ignore-scripts

# copie tous les autres dossiers et fichiers du local vers le conteneur
COPY . .

# compilation du projet (génère le dossier /dist)
RUN npm run build


# Etape 2 : production

# image utilisée pour la mise en production du projet
FROM nginx:1.26-alpine AS production-stage

# installe envsubst pour l’injection dynamique
RUN apk add --no-cache gettext

# changement d'user pour plus de sécurité
RUN chown -R nginx:nginx /etc/nginx /usr/share/nginx /var/cache/nginx /var/run /var/log/nginx
USER nginx:nginx

# Copier le fichier de configuration principal
COPY nginx_config/nginx.conf /etc/nginx/nginx.conf

# Copier le fichier template pour la substitution
COPY nginx_config/default.conf /etc/nginx/templates/default.conf.template

# copie le dossier dist généré dans le build-stage vers nginx
COPY --from=build-stage /app/dist /usr/share/nginx/html

# lance le projet avec la variable d'environnement
CMD envsubst '$VITE_API_URL' < /etc/nginx/templates/default.conf.template > /etc/nginx/conf.d/default.conf && \
    nginx -g "daemon off;"