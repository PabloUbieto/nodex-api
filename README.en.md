<p align="center">
  <a href="README.md">Español</a> | <b>English</b>
</p>

<h1 align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="assets/branding/nodex-logo-dark.png">
    <img src="assets/branding/nodex-logo.png" alt="NODEX" width="420">
  </picture>
</h1>

<p align="center">
  REST API for the NODEX online store, with a database and Docker containers.
</p>

## Description

NODEX API is the backend of NODEX, a fictional online store of premium tech accessories for workspaces. It manages products, categories, customers and orders through a MySQL database and runs locally with Docker and Docker Compose.

This is an academic project: products, prices and data are fictional. Its content will be integrated into [NODEX](https://github.com/PabloUbieto/nodex).

## Features

- Full REST CRUD for categories, products, customers, orders and order items, with HTTP status codes (200, 201, 204, 400, 404, 409) and error handling.
- Input data validation.
- Related-resource queries: products of a category and orders of a customer.
- Product search, filtering and sorting (see Swagger for the parameters).
- Statistics endpoints: products by category and sales summary.
- Database migrations applied automatically on startup.
- Runs with Docker and Docker Compose (API + MySQL), with the image published on Docker Hub.
- Interactive Swagger documentation and a Postman collection.

## Technologies

C# · .NET 8 · ASP.NET Core · Entity Framework Core · MySQL 8.4 · Docker · Docker Compose · Swagger · Postman · Git and GitHub

## Endpoints

| Resource | Route | Methods |
|---|---|---|
| Categories | `/api/categories` and `/api/categories/{id}` | GET, POST, PUT, DELETE |
| Products | `/api/products` and `/api/products/{id}` | GET, POST, PUT, DELETE |
| Products of a category | `/api/categories/{categoryId}/products` | GET |
| Customers | `/api/customers` and `/api/customers/{id}` | GET, POST, PUT, DELETE |
| Orders | `/api/orders` and `/api/orders/{id}` | GET, POST, PUT, DELETE |
| Orders of a customer | `/api/customers/{customerId}/orders` | GET |
| Statistics | `/api/statistics/products-by-category` | GET |
| Statistics | `/api/statistics/sales-summary` | GET |

## Structure

```
nodex-api/
├── assets/branding/        Project logos
├── postman/                Postman collection
├── src/NodexApi/           API source code
│   ├── Controllers/        REST endpoints
│   ├── Services/           Business logic
│   ├── Data/               Data access (EF Core)
│   ├── Models/             Entities
│   ├── DTOs/               Input and output objects
│   ├── Migrations/         Database migrations
│   └── Dockerfile
├── docker-compose.yml      API + MySQL
├── .env.example            Example environment variables
└── README.md
```

## Getting started

Requirements: Docker Desktop and Git.

1. Clone the repository:

   ```bash
   git clone https://github.com/PabloUbieto/nodex-api.git
   cd nodex-api
   ```

2. Create the environment file from the example and, if you want, change the passwords:

   ```bash
   copy .env.example .env
   ```

   On Linux or macOS use `cp .env.example .env`.

3. Pull the published image and start the containers:

   ```bash
   docker compose pull api
   docker compose up -d
   ```

4. Open Swagger at <http://localhost:9896/swagger>.

On first start, the API waits for MySQL to be ready and creates the tables automatically.

To stop everything: `docker compose down` (add `-v` to also delete the data).

### Ports

| Service | Port on your machine | Internal port |
|---|---|---|
| API | 9896 | 8080 |
| MySQL | 6989 | 3306 |

### Docker Hub image

The API is published as `pableke14/nodex-api:1.0` (<https://hub.docker.com/r/pableke14/nodex-api>) and `docker-compose.yml` uses it directly.

## Postman

Import `postman/Nodex-API.postman_collection.json` into Postman. It uses the `baseUrl` variable (default `http://localhost:9896`) and includes 27 requests with status-code tests, grouped into Categories, Customers, Products, Orders and Statistics.

## Authors

Pablo Ubieto Foncillas ([@PabloUbieto](https://github.com/PabloUbieto)) and Álvaro López Martínez ([@alvaaroms](https://github.com/alvaaroms)).

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file.
