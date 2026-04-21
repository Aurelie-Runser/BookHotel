# Étape 1 : Build
FROM node:22-alpine AS build-stage

WORKDIR /app

# Copier package.json et package-lock.json pour optimiser le cache
COPY package.json package-lock.json ./

# Installer les dépendances avec npm
RUN npm ci --ignore-scripts

# Copier tout le code source
COPY . .

RUN npm run build

# Étape 2 : Runtime (serveur de dev)
FROM node:22-alpine AS dev-stage

WORKDIR /app

COPY package*.json ./
RUN npm install

# Copier le code source
COPY . .

CMD ["npm", "run", "dev", "--", "--host"]
