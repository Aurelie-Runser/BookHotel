# Étape 1 : Build
FROM node:22-alpine AS build-stage

WORKDIR /app

COPY package*.json ./
RUN npm install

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
