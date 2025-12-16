# EcomEx: E-commerce Modular Monolith

**EcomEx** is a robust e-commerce application built using **Clean Architecture** principles, structured as a **Modular Monolith**. It leverages **CQRS (Command Query Responsibility Segregation)** via **MediatR** to ensure scalability, maintainability, and clear separation of concerns.

## 🌟 Key Architectural Decisions

### 1. Clean Architecture (Layered Structure)
The project adheres to the strict dependency rule: inner layers (Domain) must not depend on outer layers (Infrastructure, Presentation). This ensures that the core business logic remains independent of frameworks and databases.

### 2. Modular Monolith
The solution is structured as a monolith but is internally segmented into independent functional modules (e.g., Product, Order, User). This allows the application to benefit from the simplicity of a single deployment while maintaining high cohesion and loose coupling between business domains.

### 3. CQRS & MediatR
All application actions are split into **Commands** (data modification) and **Queries** (data retrieval).
* **Commands** mutate the application state.
* **Queries** simply fetch data without side effects.

**MediatR** is used to decouple the request sending (from the Presentation layer) from the request handling (in the Application layer).

## 🗂️ Solution Structure

The solution (`EcomEx.sln`) is organized into several projects, each serving a specific architectural role:

| Project Name | Type | Responsibility |
| :--- | :--- | :--- |
| **`EcomEx.Domain`** | Class Library | Contains the core business rules, entities (`Product`, `Order`), value objects, and domain events. **No external dependencies.** |
| **`EcomEx.Application`** | Class Library | Contains the application-specific logic, **Use Cases (CQRS Commands/Queries)**, MediatR Handlers, and service interfaces (e.g., `IProductRepository`). Depends only on `Domain`. |
| **`EcomEx.Infrastructure`** | Class Library | Implementation of interfaces defined in `Application`. Houses concrete implementations for persistence (e.g., Entity Framework Core), external services, and caching. |
| **`EcomEx.Shared`** | Class Library | A dedicated project for **Cross-Cutting Concerns** (our 'Core' utilities). Includes common DTOs, custom middleware definitions, base logging interfaces, and helper classes. |
| **`EcomEx.Web.Api`** | ASP.NET Core Web API | The entry point of the application. Handles HTTP requests, authentication, Dependency Injection (DI) setup, and maps requests to MediatR Commands/Queries. |
| **`tests/`** | Test Projects | Projects for unit, integration, and functional testing. |

## 🚀 Getting Started

### Prerequisites

* .NET SDK (Specific version, e.g., 8.0)
* Visual Studio or Visual Studio Code

### Running the Application

1.  **Clone the repository:**
    ```bash
    git clone [Your Repository URL]
    cd EcomEx
    ```
2.  **Restore dependencies:**
    ```bash
    dotnet restore
    ```
3.  **Run the API project:**
    ```bash
    dotnet run --project EcomEx.Web.Api
    ```
    The API will typically start on `https://localhost:5001` (or a port defined in `launchSettings.json`).

## ⚙️ Technologies Used

* **Framework:** ASP.NET Core
* **Architecture:** Clean Architecture, Modular Monolith
* **Messaging:** MediatR (for CQRS implementation)
* **ORM:** Entity Framework Core
* **Validation:** FluentValidation (for Command/Query validation)
* **Testing:** xUnit, Moq
