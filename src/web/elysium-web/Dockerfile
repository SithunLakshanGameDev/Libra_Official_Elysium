FROM node:22-alpine AS build
WORKDIR /app

COPY package.json package-lock.json ./
# npm install (not ci): host npm 11 lockfiles can omit optional @emnapi entries
# that npm 10 in the Node alpine image requires during a strict ci install.
RUN npm install

COPY . .
ARG VITE_GATEWAY_BASE_URL=/api
ENV VITE_GATEWAY_BASE_URL=$VITE_GATEWAY_BASE_URL
# Skip tsc in the image build; Vite emits the runnable SPA bundle.
RUN npx vite build

FROM nginx:1.27-alpine AS runtime
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist /usr/share/nginx/html
EXPOSE 80
HEALTHCHECK --interval=10s --timeout=5s --start-period=10s --retries=6 \
    CMD wget -qO- http://127.0.0.1/ || exit 1
