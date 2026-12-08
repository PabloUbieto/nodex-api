<p align="center">
  <b>Español</b> | <a href="README.en.md">English</a>
</p>

<h1 align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="assets/branding/nodex-logo-dark.png">
    <img src="assets/branding/nodex-logo.png" alt="NODEX" width="420">
  </picture>
</h1>

<p align="center">
  API REST de la tienda online NODEX, con base de datos y contenedores Docker.
</p>

## Descripción

NODEX API es el backend de NODEX, una tienda online ficticia de accesorios tecnológicos premium para espacios de trabajo. Gestiona productos, categorías, clientes y pedidos mediante una base de datos MySQL y se ejecuta en local con Docker y Docker Compose.

Es un proyecto académico: los productos, precios y datos son ficticios. Su contenido se integrará en [NODEX](https://github.com/PabloUbieto/nodex).

## Funcionalidades

- CRUD REST completo de categorías, productos, clientes, pedidos y líneas de pedido, con códigos de estado HTTP (200, 201, 204, 400, 404, 409) y gestión de errores.
- Validación de datos de entrada.
- Consultas de recursos relacionados: productos de una categoría y pedidos de un cliente.
- Búsqueda, filtrado y ordenación de productos (ver Swagger para los parámetros).
- Endpoints de estadísticas: productos por categoría y resumen de ventas.
- Migraciones de base de datos aplicadas automáticamente al arrancar.
- Ejecución con Docker y Docker Compose (API + MySQL), con la imagen publicada en Docker Hub.
- Documentación interactiva con Swagger y colección de Postman.

## Tecnologías

C# · .NET 8 · ASP.NET Core · Entity Framework Core · MySQL 8.4 · Docker · Docker Compose · Swagger · Postman · Git y GitHub

## Endpoints

| Recurso | Ruta | Métodos |
|---|---|---|
| Categorías | `/api/categories` y `/api/categories/{id}` | GET, POST, PUT, DELETE |
| Productos | `/api/products` y `/api/products/{id}` | GET, POST, PUT, DELETE |
| Productos de una categoría | `/api/categories/{categoryId}/products` | GET |
| Clientes | `/api/customers` y `/api/customers/{id}` | GET, POST, PUT, DELETE |
| Pedidos | `/api/orders` y `/api/orders/{id}` | GET, POST, PUT, DELETE |
| Pedidos de un cliente | `/api/customers/{customerId}/orders` | GET |
| Estadísticas | `/api/statistics/products-by-category` | GET |
| Estadísticas | `/api/statistics/sales-summary` | GET |

## Estructura

```
nodex-api/
├── assets/branding/        Logos del proyecto
├── postman/                Colección de Postman
├── src/NodexApi/           Código de la API
│   ├── Controllers/        Endpoints REST
│   ├── Services/           Lógica de negocio
│   ├── Data/               Acceso a datos (EF Core)
│   ├── Models/             Entidades
│   ├── DTOs/               Objetos de entrada y salida
│   ├── Migrations/         Migraciones de la base de datos
│   └── Dockerfile
├── docker-compose.yml      API + MySQL
├── .env.example            Variables de entorno de ejemplo
└── README.md
```

## Puesta en marcha

Requisitos: Docker Desktop y Git.

1. Clona el repositorio:

   ```bash
   git clone https://github.com/PabloUbieto/nodex-api.git
   cd nodex-api
   ```

2. Crea el archivo de variables de entorno a partir del ejemplo y, si quieres, cambia las claves:

   ```bash
   copy .env.example .env
   ```

   En Linux o macOS usa `cp .env.example .env`.

3. Descarga la imagen publicada y arranca los contenedores:

   ```bash
   docker compose pull api
   docker compose up -d
   ```

4. Abre Swagger en <http://localhost:9896/swagger>.

La primera vez, la API espera a que MySQL esté listo y crea las tablas automáticamente.

Para parar todo: `docker compose down` (añade `-v` si quieres borrar también los datos).

### Puertos

| Servicio | Puerto en tu equipo | Puerto interno |
|---|---|---|
| API | 9896 | 8080 |
| MySQL | 6989 | 3306 |

### Imagen en Docker Hub

La API se publica como `pableke14/nodex-api:1.0` (<https://hub.docker.com/r/pableke14/nodex-api>) y `docker-compose.yml` la usa directamente.

## Postman

Importa `postman/Nodex-API.postman_collection.json` en Postman. Usa la variable `baseUrl` (por defecto `http://localhost:9896`) e incluye 27 peticiones con tests de código de estado, agrupadas en Categories, Customers, Products, Orders y Statistics.

## Autores

Pablo Ubieto Foncillas ([@PabloUbieto](https://github.com/PabloUbieto)) y Álvaro López Martínez ([@alvaaroms](https://github.com/alvaaroms)).

## Licencia

Proyecto bajo licencia MIT. Consulta el archivo [LICENSE](LICENSE).
