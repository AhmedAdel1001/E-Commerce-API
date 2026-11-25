# E-Commerce ASP.NET Core Web API 🛒

A modular, clean **E-Commerce Web API** built with **ASP.NET Core 8.0** following **Onion Architecture** principles and Entity Framework Core with SQL Server.

---

## 🏛️ Architecture Overview (Onion Architecture)

The solution is divided into 4 distinct layers where dependencies flow **strictly inward**:

```
                    ┌─────────────────────────┐
                    │    E_Commerce.API       │  (Presentation & Composition Root)
                    └───────────┬─────────────┘
                                │
               ┌────────────────┴────────────────┐
               ▼                                 ▼
   ┌───────────────────────┐         ┌───────────────────────┐
   │ E_Commerce.Application│         │E_Commerce.Infrastructure│
   └───────────┬───────────┘         └───────────┬───────────┘
               │                                 │
               └────────────────┬────────────────┘
                                ▼
                    ┌─────────────────────────┐
                    │    E_Commerce.Domain    │  (Entities & Contracts - Center)
                    └─────────────────────────┘
```

### 1. `E_Commerce.Domain` (Core)
- **Zero dependencies** on other projects or external frameworks.
- **Entities**:
  - `BaseEntity`: Abstract base class with `Id`.
  - `Product`: Main product entity with `Name`, `Description`, `PictureUrl`, `Price`, `BrandId`, `TypeId`, and navigation properties.
  - `ProductBrand`: Brand lookup entity (`Id`, `Name`).
  - `ProductType`: Type lookup entity (`Id`, `Name`).
- **Contracts**:
  - `IGenericRepository<T>`: Interface for generic data operations (`GetAllAsync`, `GetByIdAsync`).
  - `IUnitOfWork`: Coordinates repositories and database transactions.

### 2. `E_Commerce.Application` (Business Logic)
- **Depends only on `E_Commerce.Domain`**.
- Completely decoupled from `DbContext`, EF Core, or HTTP context.
- **Services**:
  - `IProductService` / `ProductService`: Encapsulates use-case logic and retrieves products, brands, and types using `IUnitOfWork`.

### 3. `E_Commerce.Infrastructure` (Data Access & External Concerns)
- **Depends on `E_Commerce.Domain` and `E_Commerce.Application`**.
- **EF Core & SQL Server**:
  - `AppDbContext`: Manages database sets and applies configurations via Assembly scanning.
  - **Fluent API Configurations**:
    - `Product.Name`: `nvarchar(100)`, Required.
    - `Product.Description`: `nvarchar(500)`, Required.
    - `Product.PictureUrl`: `nvarchar(200)`, Required.
    - `Product.Price`: `decimal(18,2)`, Required.
    - Foreign keys to `BrandId` and `TypeId` with `Restrict` behavior.
  - **Repositories**: `GenericRepository<T>` and `UnitOfWork` implementations.
  - **Data Seeding**: `AppDbContextSeed` automatically seeds initial brands, types, and products on application startup.
  - **Migrations**: Pre-generated migration `InitialCreate`.

### 4. `E_Commerce.API` (Presentation & Runnable Host)
- **Composition Root** connecting Application and Infrastructure.
- **Controllers**:
  - `ProductsController`: Exposes the 4 RESTful endpoints.
- **`Program.cs`**:
  - Configures dependency injection (`IUnitOfWork`, `IProductService`, Repositories).
  - Configures SQL Server database context.
  - Automatically migrates and seeds the database upon startup.
  - Sets up Swagger / OpenAPI.

---

## 🚀 REST API Endpoints

| Method | Endpoint | Description | Status Code |
|---|---|---|---|
| `GET` | `/api/products` | Retrieve all products (including brand & type) | `200 OK` |
| `GET` | `/api/products/{id}` | Retrieve a specific product by ID | `200 OK` / `404 Not Found` |
| `GET` | `/api/products/brands` | Retrieve all product brands | `200 OK` |
| `GET` | `/api/products/types` | Retrieve all product types | `200 OK` |

---

## ⚙️ Getting Started

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
- [Microsoft SQL Server](https://www.microsoft.com/sql-server) (or SQL Server LocalDB)

### Database Configuration
Update the connection string in `E_Commerce.API/appsettings.json` if needed:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=E_CommerceDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true;"
  }
}
```

### Running the API
1. Clone the repository:
   ```bash
   git clone https://github.com/AhmedAdel1001/E-Commerce.git
   cd E-Commerce
   ```
2. Build the solution:
   ```bash
   dotnet build
   ```
3. Update the database (optional, as `Program.cs` runs migrations automatically):
   ```bash
   dotnet dotnet-ef database update --project E_Commerce.Infrastructure --startup-project E_Commerce.API
   ```
4. Run the API:
   ```bash
   dotnet run --project E_Commerce.API
   ```
5. Explore via Swagger UI:
   Navigate to `http://localhost:5032/swagger` in your browser.
