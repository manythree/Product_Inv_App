# Product Inventory Management System

A professional-grade WinForms application demonstrating SOLID principles, design patterns, and clean architecture.

## Features

- ✅ **Add Products**: Create new products with name, description, price, and quantity
- ✅ **View Products**: Display all products in a responsive DataGridView
- ✅ **Search & Filter**: Real-time search by product name
- ✅ **Edit Products**: Modify existing product information
- ✅ **Delete Products**: Remove products from inventory with confirmation
- ✅ **In-Memory Storage**: No external database required

## Architecture & Design Patterns

### Layered Architecture

```
UI Layer (WinForms)
    ↓ (Depends on)
Service Layer (Business Logic)
    ↓ (Depends on)
Repository Layer (Data Access)
    ↓ (Depends on)
Domain Models
```

### SOLID Principles Applied

#### 1. **Single Responsibility Principle (SRP)**
- `Product`: Represents a single domain entity with validation
- `ProductService`: Handles only business logic
- `InMemoryProductRepository`: Handles only data access
- `MainForm`: UI coordination only

#### 2. **Open/Closed Principle (OCP)**
- Application is open for extension through new implementations of `IProductRepository`
- Can easily add `DatabaseProductRepository`, `FileStorageProductRepository`, etc., without modifying existing code

#### 3. **Liskov Substitution Principle (LSP)**
- `InMemoryProductRepository` can be substituted with any other `IProductRepository` implementation
- Service layer only depends on the interface, not concrete implementation

#### 4. **Interface Segregation Principle (ISP)**
- `IProductService` contains only relevant product operations
- `IProductRepository` is focused on data access contracts
- No bloated interfaces with unnecessary methods

#### 5. **Dependency Inversion Principle (DIP)**
- High-level modules (UI, Service) depend on abstractions (Interfaces)
- Low-level modules (Repository implementations) implement abstractions
- Injection of dependencies through constructors

### Design Patterns Used

#### 1. **Repository Pattern**
```
IProductRepository (Interface)
    ├── InMemoryProductRepository (In-Memory Implementation)
    └── [Future: DatabaseProductRepository, JsonStorageRepository, etc.]
```
**Benefit**: Abstracts data access, allowing easy switching between storage mechanisms

#### 2. **Service/Facade Pattern**
```
IProductService (Interface)
    └── ProductService (Implementation)
```
**Benefit**: Encapsulates business logic and coordinates between UI and repository

#### 3. **Dependency Injection (Constructor Injection)**
```csharp
public ProductService(IProductRepository repository)
{
    _repository = repository;
}
```
**Benefit**: Loose coupling, easier testing, and flexibility in dependency management

#### 4. **Service Locator Pattern** (in Program.cs)
```csharp
SimpleServiceContainer container = new();
container.Register<IProductRepository, InMemoryProductRepository>();
```
**Benefit**: Central point for dependency configuration

## Project Structure

```
ProductInventoryApp/
├── Models/
│   └── Product.cs                    # Domain model with validation
├── Repositories/
│   ├── IProductRepository.cs         # Data access interface
│   └── InMemoryProductRepository.cs  # In-memory implementation
├── Services/
│   ├── IProductService.cs            # Business logic interface
│   └── ProductService.cs             # Business logic implementation
├── UI/
│   ├── MainForm.cs                   # Main application window
│   └── AddEditProductForm.cs         # Product form dialog
├── Program.cs                        # Entry point & DI setup
├── ProductInventoryApp.csproj        # Project file
└── README.md                         # This file
```

## Key Classes

### Product (Domain Model)
```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}
```
- Encapsulates product data
- Validates all inputs
- Self-validating model

### IProductRepository (Data Access Contract)
```csharp
public interface IProductRepository
{
    IEnumerable<Product> GetAll();
    Product? GetById(int id);
    IEnumerable<Product> SearchByName(string name);
    void Add(Product product);
    void Update(Product product);
    bool Delete(int id);
    int GetNextId();
}
```

### IProductService (Business Logic Contract)
```csharp
public interface IProductService
{
    IEnumerable<Product> GetAllProducts();
    Product CreateProduct(string name, string description, decimal price, int quantity);
    IEnumerable<Product> SearchProducts(string searchTerm);
    void UpdateProduct(int id, string name, string description, decimal price, int quantity);
    bool DeleteProduct(int id);
    Product? GetProductById(int id);
}
```

## How to Build and Run

### Prerequisites
- .NET 6.0 SDK or later
- Visual Studio 2022, Rider, or any C# IDE

### Build Steps

#### Option 1: Using Command Line
```bash
# Navigate to project directory
cd ProductInventoryApp

# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run
```

#### Option 2: Using Visual Studio
1. Open the `ProductInventoryApp` folder in Visual Studio
2. Right-click on the project → "Restore NuGet Packages"
3. Press `F5` to build and run

## Usage Guide

### Adding a Product
1. Click the **"+ Add Product"** button in the toolbar
2. Enter product details in the dialog:
   - Product Name (required)
   - Description (optional)
   - Price (must be ≥ 0)
   - Quantity (must be ≥ 0)
3. Click **"Save"** to add the product

### Searching for Products
1. Type in the **"Search by Name"** textbox
2. Results filter in real-time as you type
3. Click **"Clear"** to reset the search

### Editing a Product
1. Click the **"Edit"** button in the desired row
2. Modify the product information
3. Click **"Save"** to update

### Deleting a Product
1. Click the **"Delete"** button in the desired row
2. Confirm the deletion in the dialog
3. Product is removed from inventory

### Refreshing the List
- Click the **"Refresh"** button to reload all products and clear the search

## Extensibility Examples

### Adding a Database Repository

```csharp
// Create a new implementation
public class SqlServerProductRepository : IProductRepository
{
    private readonly string _connectionString;

    public SqlServerProductRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IEnumerable<Product> GetAll()
    {
        // Implementation using SQL
    }

    // ... other interface methods
}

// In Program.cs, simply change the registration:
// container.Register<IProductRepository, SqlServerProductRepository>();
// No other code needs to change!
```

### Adding JSON File Storage

```csharp
public class JsonFileProductRepository : IProductRepository
{
    private readonly string _filePath;

    public JsonFileProductRepository(string filePath)
    {
        _filePath = filePath;
    }

    // Implement using JSON serialization
}
```

### Unit Testing Support

The architecture makes unit testing straightforward:

```csharp
[TestClass]
public class ProductServiceTests
{
    private IProductService _service;
    private Mock<IProductRepository> _mockRepository;

    [TestInitialize]
    public void Setup()
    {
        _mockRepository = new Mock<IProductRepository>();
        _service = new ProductService(_mockRepository.Object);
    }

    [TestMethod]
    public void CreateProduct_WithValidData_ShouldSucceed()
    {
        // Arrange
        var product = new Product(1, "Test", "Desc", 99.99m, 10);
        _mockRepository.Setup(r => r.Add(It.IsAny<Product>()));

        // Act
        var result = _service.CreateProduct("Test", "Desc", 99.99m, 10);

        // Assert
        _mockRepository.Verify(r => r.Add(It.IsAny<Product>()), Times.Once);
    }
}
```

## Validation

- **Product Name**: Required, cannot be empty
- **Price**: Must be a valid decimal ≥ 0
- **Quantity**: Must be a valid integer ≥ 0
- **Duplicate IDs**: Prevented by repository

## Sample Data

The application comes pre-loaded with sample products:
- Laptop ($1299.99) - 15 units
- Wireless Mouse ($29.99) - 50 units
- USB-C Cable ($19.99) - 100 units
- 4K Monitor ($499.99) - 8 units
- Mechanical Keyboard ($149.99) - 25 units

## Future Enhancement Opportunities

1. **Persistence Layer**
   - Add SQL Server/SQLite database support
   - Implement JSON file storage
   - Add export to CSV/Excel

2. **UI Improvements**
   - Add sorting by clicking column headers
   - Implement pagination for large datasets
   - Add product categories/tags
   - Multi-language support

3. **Advanced Features**
   - Product images/thumbnails
   - Stock alerts and notifications
   - Inventory history/audit logs
   - Barcode scanning support
   - Sales tracking

4. **Testing**
   - Unit tests for service layer
   - Integration tests for repository layer
   - UI automation tests

## Design Principles Summary

| Principle | Implementation |
|-----------|-----------------|
| **DRY** | Shared validation logic, centralized business rules |
| **KISS** | Simple, readable code with clear responsibilities |
| **YAGNI** | No unnecessary features, focus on core functionality |
| **SoC** | Separation of concerns across layers |
| **SOLID** | All five SOLID principles rigorously applied |

## Code Quality

- ✅ Proper null checking and exception handling
- ✅ Thread-safe repository with lock statements
- ✅ Comprehensive input validation
- ✅ XML documentation comments
- ✅ Meaningful variable and method names
- ✅ Consistent code formatting

## License

This project is provided as-is for educational purposes.

## Author Notes

This application demonstrates enterprise-level architecture principles suitable for much larger projects. The separation of concerns, use of interfaces, and dependency injection pattern make this codebase:

- **Easy to test** - Mock dependencies in unit tests
- **Easy to extend** - Add new features without modifying existing code
- **Easy to maintain** - Clear structure and responsibilities
- **Easy to scale** - Architecture supports database integration and more complex features

The code serves as a foundation that can grow into a full-featured inventory management system without major refactoring.
