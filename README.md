# E-Commerce ASP.NET Core Web API 🛒

A clean, modular **E-Commerce Web API** built with **ASP.NET Core 8.0** following **Onion Architecture** principles, Entity Framework Core, SQL Server, and AutoMapper.

---

## 🏛️ Architecture Overview (Onion Architecture)

The solution is structured into 4 layers where dependencies flow **strictly inward**:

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
- **Zero dependencies** on external frameworks or projects.
- **Entities**:
  - `BaseEntity<TKey>`: Generic base class for all domain entities.
  - `Product`: Main product entity with `Name`, `Description`, `PictureUrl`, `Price`, `BrandId`, `TypeId`, and navigation properties (`Brand`, `Type`).
  - `ProductBrand`: Brand lookup entity (`Id`, `Name`).
  - `ProductType`: Type lookup entity (`Id`, `Name`).
- **Contracts**:
  - `IGenericRepository<TEntity, TKey>`: CRUD operations contract (`GetByIdAsync`, `GetAllAsync`, `Add`, `Update`, `Delete`).
  - `IUnitOfWork`: Coordinates repositories and manages atomic transactions (`GetRepository<TEntity, TKey>()`, `SaveChangesAsync()`).

### 2. `E_Commerce.Application` (Business Logic)
- **Depends only on `E_Commerce.Domain`**.
- Decoupled from `DbContext`, EF Core, or HTTP context.
- **DTOs**:
  - `ProductDto`: Formatted product data including `ProductBrand` (string) and `ProductType` (string).
  - `BrandDto`: `Id`, `Name`.
  - `TypeDto`: `Id`, `Name`.
- **Mapping & Resolvers**:
  - `MappingProfile`: AutoMapper profile mapping domain entities to DTOs.
  - `PictureUrlResolver`: Value resolver appending `BaseUrl` (from `appsettings.json`) to relative image paths.
- **Services**:
  - `IProductService` / `ProductService`: Handles use-case orchestration using `IUnitOfWork` and maps entities via `IMapper`.

### 3. `E_Commerce.Infrastructure` (Data Access)
- **Depends on `E_Commerce.Domain` and `E_Commerce.Application`**.
- **EF Core & SQL Server**:
  - `AppDbContext`: Manages database sets and applies Fluent API configurations via assembly scanning.
  - **Configurations**:
    - `Product`: Constraints for Name (100), Description (500), PictureUrl (200), Price (decimal(18,2)), and foreign keys.
    - `ProductBrand` and `ProductType` constraints.
  - **Repositories**: `GenericRepository<TEntity, TKey>` and `UnitOfWork` implementations.
  - **Data Seeding**: `AppDbContextSeed` automatically seeds:
    - 6 Brands: `H&M`, `ZARA`, `Nike`, `Activ`, `Mango`, `Levi's`
    - 4 Types: `Tops`, `Bottoms`, `Outerwear & Dresses`, `Accessories & Footwear`
    - 13 Products with images, descriptions, and foreign key relations.

### 4. `E_Commerce.API` (Composition Root & Host)
- **Composition Root** connecting Application and Infrastructure.
- **Static Files**: Serves product images from `wwwroot/images/Products/`.
- **Controllers**:
  - `ProductsController`: Exposes the 4 RESTful endpoints returning DTOs.
- **`Program.cs`**:
  - Configures DI (`IUnitOfWork`, `IProductService`, AutoMapper, EF Core).
  - Enables Static Files (`app.UseStaticFiles()`).
  - Runs automatic database migration and idempotent seeding on startup.
- **`Products.http`**: Ready-to-run HTTP requests for testing all endpoints.

---

## 🚀 REST API Endpoints

| Method | Endpoint | Description | Status Code |
|---|---|---|---|
| `GET` | `/api/products` | Retrieve all products as `IEnumerable<ProductDto>` | `200 OK` |
| `GET` | `/api/products/{id}` | Retrieve a specific product by ID | `200 OK` / `404 Not Found` |
| `GET` | `/api/products/brands` | Retrieve all brands as `IEnumerable<BrandDto>` | `200 OK` |
| `GET` | `/api/products/types` | Retrieve all types as `IEnumerable<TypeDto>` | `200 OK` |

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
  },
  "BaseUrl": "https://localhost:7180/"
}
```

### Running the API
1. Build the solution:
   ```bash
   dotnet build
   ```
2. Run the API:
   ```bash
   dotnet run --project E_Commerce.API
   ```
3. Explore via Swagger UI:
   Navigate to `http://localhost:5032/swagger` in your browser.
4. Or run tests using `Products.http` directly in Visual Studio or VS Code.
