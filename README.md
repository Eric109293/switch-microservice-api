# Clean Architecture Project

A .NET 8 Web API project implementing Clean Architecture principles with Domain-Driven Design (DDD) patterns, following the structure from [Nextgen.MyUL.RCP.Services](https://github.com/Underwriters-Labs/Nextgen.MyUL.RCP.Services).

## Project Structure

### App.Domain
The Domain layer contains:
- **Entities**: Business entities (Customer, Product) - inherit from `BaseAuditableEntity`
- **Common Models**: 
  - `BaseEntity`: Base class with `Id` (int) and `RowVersion` (ulong)
  - `BaseAuditableEntity`: Extends BaseEntity with audit fields (Created, CreatedBy, LastModified, LastModifiedBy)

### App.Application
The Application layer contains:
- **Commands**: CQRS command handlers (CreateProduct, CreateCustomer)
- **Queries**: CQRS query handlers (GetProducts)
- **Interfaces**: Repository and service interfaces
- **Validators**: FluentValidation validators
- **Behaviors**: MediatR pipeline behaviors (ValidationBehavior)

### App.Infrastructure
The Infrastructure layer contains:
- **DbContext**: Entity Framework Core database context
- **Configurations**: Entity type configurations for code-first approach
- **Repositories**: Repository implementations
- **Services**: Infrastructure services (DateTimeProvider)

### App.Api
The API layer contains:
- **Controllers**: API endpoints (ProductsController, CustomersController)
- **Middleware**: Error handling middleware
- **Program.cs**: Application configuration and startup

## Key Architectural Patterns

### Entity Pattern (from Nextgen.MyUL.RCP.Services)
All entities inherit from `BaseAuditableEntity` which provides:
- `Id` (int) - Auto-generated primary key
- `RowVersion` (ulong) - Concurrency token
- `Created` (DateTimeOffset) - Creation timestamp
- `CreatedBy` (string) - Creator identifier
- `LastModified` (DateTimeOffset) - Last modification timestamp
- `LastModifiedBy` (string) - Last modifier identifier

### Entity Example
```csharp
public sealed class Product : BaseAuditableEntity
{
    private Product() { }
    
    private Product(string name, float interestRate)
    {
        Name = name;
        InterestRate = interestRate;
    }

    public string Name { get; private set; } = string.Empty;
    public float InterestRate { get; private set; }

    public static Product Create(string name, float interestRate)
    {
        return new Product(name, interestRate);
    }
}
```

## Technologies Used

- **.NET 8**: Latest .NET framework
- **Entity Framework Core**: ORM with SQL Server provider
- **MediatR**: CQRS implementation
- **FluentValidation**: Request validation
- **ErrorOr**: Functional error handling
- **Scalar**: Modern API documentation (replacing Swagger)

## Database Setup

The project uses Entity Framework Core with Code-First approach and SQL Server.

### Create Initial Migration

```bash
dotnet ef migrations add InitialCreate --project App.Infrastructure --startup-project App.Api
```

### Update Database

```bash
dotnet ef database update --project App.Infrastructure --startup-project App.Api
```

## Running the Application

```bash
cd App.Api
dotnet run
```

The API will be available at:
- HTTPS: https://localhost:5001
- HTTP: http://localhost:5000

## API Documentation

Access the Scalar API documentation at:
- https://localhost:5001/scalar/v1

## API Endpoints

### Products
- `GET /api/products` - Get all products
- `POST /api/products` - Create a new product

### Customers
- `POST /api/customers` - Create a new customer

## Architecture Highlights

### Clean Architecture
- **Domain Layer**: Core business logic, no dependencies
- **Application Layer**: Use cases and business rules
- **Infrastructure Layer**: External concerns (database, services)
- **API Layer**: Entry point and presentation

### Code-First Approach
- Entity configurations in Infrastructure layer
- Strongly-typed entity configurations using `IEntityTypeConfiguration<T>`
- Audit fields (Created, CreatedBy, LastModified, LastModifiedBy) on all entities
- RowVersion for optimistic concurrency control

### Error Handling
- **ErrorOr**: Functional error handling throughout the application
- **Middleware**: Global exception handling
- **Validation**: FluentValidation with MediatR pipeline behavior

### CQRS Pattern
- Commands for write operations
- Queries for read operations
- MediatR for mediator pattern implementation

## Differences from BEInfra Reference

This implementation follows the **Nextgen.MyUL.RCP.Services** pattern instead of the original BEInfra reference:

### Entity Design
- **Int IDs** instead of Guid-based ValueObjects
- **BaseAuditableEntity** with built-in audit fields
- **RowVersion** for concurrency control
- **Private constructors** with factory methods

### Sample Entities
- Customer and Product entities follow the new pattern
- No ValueObjects for IDs (using int directly)
- Audit fields automatically managed by EF Core

## Sample Requests

### Create Product
```json
POST /api/products
{
  "name": "Personal Loan",
  "interestRate": 5.5
}
```

### Create Customer
```json
POST /api/customers
{
  "term": "Long Term",
  "title": "Mr.",
  "firstName": "John",
  "lastName": "Doe",
  "dateOfBirth": "1990-01-01T00:00:00",
  "mobile": "1234567890",
  "email": "john.doe@example.com",
  "amountRequired": 50000
}
```

## Configuration

Update the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CleanArchitectureDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

## Development Notes

This project structure mirrors the **Nextgen.MyUL.RCP.Services** repository:
- Uses `BaseEntity` and `BaseAuditableEntity` pattern
- Integer primary keys (not GUIDs)
- RowVersion for optimistic concurrency
- Audit fields on all entities
- Private constructors with static factory methods
- Entity configurations with all audit and concurrency fields configured
