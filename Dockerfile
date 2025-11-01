# Étape 1 : Build
FROM node:22-alpine AS build-stage

WORKDIR /app

COPY package*.json ./
RUN npm ci

COPY . .

RUN npm run build

# Étape 2 : Runtime (serveur de dev)
FROM node:22-alpine AS dev-stage

WORKDIR /app

COPY package*.json ./
RUN npm ci

# Copier le code source
COPY . .

# Port Vite
EXPOSE 5173

# Activer le polling pour WSL/Docker Desktop
ENV CHOKIDAR_USEPOLLING=true

CMD ["npm", "run", "dev", "--", "--host"]
