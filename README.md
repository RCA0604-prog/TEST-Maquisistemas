# TEST-MAQUISISTEMAS SRP

API REST para gestión de productos desarrollada con **.NET 10**, aplicando **CQRS**, **Mediator Pattern**, **Repository Pattern** y **Clean Architecture**.

---

## Tecnologías

-.NET 10
- ASP .NET CORE WEB API
- Entity Framework Core + SQLite
- MediatR (CQRS)
- Swagger/OpenAPI
- xUnit + Moq (TDD)
---

## Estructura del proyecto

El proyecto sigue los principios de **Clean Architecture** y **N-Capas**:

- **SRP.Api**: Controladores, DTOs, Middleware
- **SRP.Application**: Commands, Queries, Handlers
- **SRP.Domain**: Entidades, Enums
- **SRP.Infrastructure**: Persistencia (EF Core + SQLite), Servicios Externos, Cache
- **SRP.Tests**: Pruebas Unitarias (xUnit + Moq)

## Patrones de Diseño Implementados

| Patrón | Implementación |
|--------|---------------|
| **CQRS** | Commands (Create, Update) y Queries (GetById) separados |
| **Mediator** | MediatR para desacoplar controladores de la lógica |
| **Repository** | Abstracción del acceso a datos con IProductRepository |
| **SOLID** | Aplicado en todas las capas |
| **Clean Code** | Código limpio y mantenible |

## Requisitos Previos
- **.NET 10 SDK**
- **SQLite**

## Como ejecutar el proyecto

### 1. Clonar el repositorio
git clone https://github.com/RCA0604-prog/TEST-Maquisistemas.git
### 2. Restaurar dependencias
dotnet restore
### 3. Configurar BD (SQLite)
**Motor:** SQLite
**Archivo:** SRP.Api/App_Data/products.db
**ORM:** Entity Framework Core
cd SRP.Api
dotnet ef database update
### 4. Ejecutar la API
dotnet run
