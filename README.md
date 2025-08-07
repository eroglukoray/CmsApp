# CMS App – Microservice Architecture

This project is a **Content Management System** consisting of microservices built with **.NET 8**, designed to demonstrate communication between services via REST, and containerized using Docker Compose.

## 🧱 Microservices

- **ContentService**
  - Manages articles/content (title, body, userId)
  - Persists data in PostgreSQL
  - Communicates with `UserService` via HTTP

- **UserService**
  - Manages user records
  - Persists data in PostgreSQL

## 🔧 Technologies Used

- .NET 8
- Entity Framework Core
- PostgreSQL (via Docker)
- Docker & Docker Compose
- RESTful HTTP communication
- xUnit 

## 🚀 Getting Started

### Prerequisites

- Docker
- Docker Compose
- .NET 8 SDK

### Run All Services

```bash
docker-compose up --build
```

### Endpoints

| Service         | Swagger URL                  |
|----------------|-------------------------------|
| ContentService | http://localhost:7001/swagger |
| UserService    | http://localhost:7002/swagger |

## 🧪 Testing

Tests are written using **xUnit** and cover:

- Entity validations
- Service logic
- REST controller endpoints

You can run all tests with:

```bash
dotnet test
```

## 📂 Project Structure

```
CmsApp/
│
├── ContentService/           # Content microservice
│   ├── Controllers/
│   ├── Data/
│   ├── DTOs/
│   └── Services/
│
├── UserService/              # User microservice
│   ├── Controllers/
│   ├── Data/
│   └── Services/
│
├── CmsApp.Shared/            # Shared models & utilities
│
├── docker-compose.yml        # All services run here
└── README.md
```

## 📌 Notes

- Each microservice uses its own DB context and PostgreSQL instance.
- The ContentService validates User existence via REST before creating content.
- Project can be extended with RabbitMQ for asynchronous communication (not required in this implementation).
