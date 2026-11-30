FROM node:20-alpine AS build
WORKDIR /app

COPY frontend/web-app/package*.json ./
RUN npm ci

COPY frontend/web-app/ ./
RUN npm run build -- --configuration production

FROM nginx:alpine AS final
COPY infra/docker/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist/web-app/browser /usr/share/nginx/html
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
