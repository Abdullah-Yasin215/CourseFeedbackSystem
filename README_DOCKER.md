# Docker Instructions

This project has been configured to run with Docker Compose.

## Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop) installed and running.

## How to Run

1. Open a terminal in the `Project` directory (where `docker-compose.yml` is located).
2. Run the following command:

   ```bash
   docker-compose up --build -d
   ```

3. Wait for the services to start.
   - The **Database** (`db`) takes a few seconds to initialize.
   - The **Migrator** (`migrator`) will run automatically to create/update the database schema and seed initial data.
   - The **Backend** (`backend`) will wait for the migrator to finish before starting.

## Accessing the Application

- **Frontend**: [http://localhost:4200](http://localhost:4200)
- **Backend API (Swagger)**: [http://localhost:8080/swagger](http://localhost:8080/swagger)

## Troubleshooting

- View logs for a specific service:
  ```bash
  docker-compose logs -f backend
  docker-compose logs -f migrator
  ```

- Stop and remove everything (including database volume):
  ```bash
  docker-compose down -v
  ```

## Deployment Note

If deploying to a remote server, update `angular/src/assets/appconfig.container.json` and `docker-compose.yml` to replace `localhost` with your server's domain or IP address.
