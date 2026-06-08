# Quick Start Guide

## 5-Minute Setup

### Prerequisites Check
```bash
dotnet --version  # Should be 6.0 or higher
```

### Build & Run

#### Option 1: Command Line (Any OS)
```bash
# Navigate to project
cd ProductInventoryApp

# Build
dotnet build

# Run
dotnet run
```

#### Option 2: Visual Studio 2022
1. File → Open Folder → Select `ProductInventoryApp`
2. Press `F5`

#### Option 3: Visual Studio Code
1. Open folder in VS Code
2. Open Terminal (Ctrl+`)
3. Run `dotnet run`

## First Steps

### 1. View Sample Products
- Application loads with 5 sample products
- See them in the main grid

### 2. Add a Product
- Click "+ Add Product"
- Fill form:
  - Name: "Test Product"
  - Description: "A test"
  - Price: "29.99"
  - Quantity: "100"
- Click Save

### 3. Search Products
- Type "Test" in search box
- See filtering in real-time

### 4. Edit a Product
- Click Edit on any row
- Modify values
- Save changes

### 5. Delete a Product
- Click Delete on any row
- Confirm deletion

## Architecture Quick Reference

```
Models/
  └─ Product.cs                  ← Data structure with validation

Services/
  ├─ IProductService.cs          ← Business logic interface
  └─ ProductService.cs           ← Business logic implementation

Repositories/
  ├─ IProductRepository.cs       ← Data access interface
  └─ InMemoryProductRepository.cs ← In-memory storage

UI/
  ├─ MainForm.cs                 ← Main window
  └─ AddEditProductForm.cs       ← Product dialog

Program.cs                        ← Entry point & dependency setup
```

## Key Files to Understand

### 1. **Product.cs** (Start here)
- Domain model
- Self-validating properties
- 40 lines

### 2. **ProductService.cs**
- Business logic
- Uses IProductRepository
- 60 lines

### 3. **InMemoryProductRepository.cs**
- Data storage (in-memory)
- Thread-safe with locks
- 100 lines

### 4. **MainForm.cs**
- Main UI
- Event handling
- 300+ lines (large, but manageable)

### 5. **Program.cs**
- DI container setup
- Application startup
- SimpleServiceContainer implementation

## Common Tasks

### Add a New Feature

Example: Add product category

#### 1. Update Model
```csharp
// Product.cs
public class Product
{
    public string Category { get; set; }  // Add this
    // ... existing code
}
```

#### 2. Update Repository Interface
```csharp
// IProductRepository.cs
public interface IProductRepository
{
    // Existing methods...
    IEnumerable<Product> GetByCategory(string category);  // Add this
}
```

#### 3. Update Repository Implementation
```csharp
// InMemoryProductRepository.cs
public IEnumerable<Product> GetByCategory(string category)
{
    return _products.Where(p => p.Category == category);
}
```

#### 4. Update Service Interface
```csharp
// IProductService.cs
IEnumerable<Product> GetProductsByCategory(string category);
```

#### 5. Update Service Implementation
```csharp
// ProductService.cs
public IEnumerable<Product> GetProductsByCategory(string category)
{
    return _repository.GetByCategory(category);
}
```

#### 6. Update UI
```csharp
// MainForm.cs - Add new controls and event handlers
```

### Switch to Database Storage

Only 3 steps:

#### 1. Create New Repository
```csharp
// Repositories/SqlServerProductRepository.cs
public class SqlServerProductRepository : IProductRepository
{
    private readonly string _connectionString;
    
    public SqlServerProductRepository(string connectionString)
    {
        _connectionString = connectionString;
    }
    
    public IEnumerable<Product> GetAll()
    {
        // SQL implementation
    }
    
    // Implement other interface methods...
}
```

#### 2. Update Program.cs
```csharp
// Change this line:
container.Register<IProductRepository, InMemoryProductRepository>();

// To this:
container.Register<IProductRepository, SqlServerProductRepository>();
```

#### 3. That's it!
- All other code works unchanged
- No modifications needed to ProductService or UI

## Testing Examples

### Unit Test Example
```csharp
[TestClass]
public class ProductServiceTests
{
    [TestMethod]
    public void CreateProduct_WithValidData_ReturnsProduct()
    {
        // Arrange
        var mockRepo = new Mock<IProductRepository>();
        mockRepo.Setup(r => r.GetNextId()).Returns(1);
        var service = new ProductService(mockRepo.Object);
        
        // Act
        var product = service.CreateProduct("Laptop", "A laptop", 999.99m, 10);
        
        // Assert
        Assert.IsNotNull(product);
        Assert.AreEqual("Laptop", product.Name);
        Assert.AreEqual(999.99m, product.Price);
    }
}
```

### Integration Test Example
```csharp
[TestClass]
public class IntegrationTests
{
    private IProductRepository _repository;
    private IProductService _service;
    
    [TestInitialize]
    public void Setup()
    {
        _repository = new InMemoryProductRepository();
        _service = new ProductService(_repository);
    }
    
    [TestMethod]
    public void AddProduct_Then_SearchByName_ReturnsProduct()
    {
        // Arrange
        var product = _service.CreateProduct("Test", "Desc", 99.99m, 5);
        
        // Act
        var results = _service.SearchProducts("Test");
        
        // Assert
        Assert.AreEqual(1, results.Count());
    }
}
```

## File Structure Summary

```
ProductInventoryApp/
├── Models/
│   └── Product.cs                           (40 lines)
├── Repositories/
│   ├── IProductRepository.cs                (30 lines)
│   └── InMemoryProductRepository.cs        (100 lines)
├── Services/
│   ├── IProductService.cs                   (25 lines)
│   └── ProductService.cs                    (60 lines)
├── UI/
│   ├── MainForm.cs                         (300+ lines)
│   └── AddEditProductForm.cs               (250+ lines)
├── Program.cs                              (100 lines)
├── ProductInventoryApp.csproj
├── README.md                               (Main documentation)
├── ARCHITECTURE.md                         (Design details)
├── QUICKSTART.md                          (This file)
└── .gitignore
```

**Total Lines of Code (excluding comments & blank lines): ~900**

## SOLID Principles Checklist

- ✅ **S**ingle Responsibility: Each class has one job
- ✅ **O**pen/Closed: Open for extension, closed for modification
- ✅ **L**iskov Substitution: Implementations are interchangeable
- ✅ **I**nterface Segregation: Focused interfaces
- ✅ **D**ependency Inversion: Depend on abstractions, not concretes

## Design Patterns Used

1. **Repository Pattern** - Data access abstraction
2. **Service/Facade Pattern** - Business logic coordination
3. **Dependency Injection** - Constructor-based injection
4. **Service Locator** - SimpleServiceContainer for DI

## Troubleshooting

### Build Error: "The type or namespace name 'Form' does not exist"
**Solution**: Make sure you're using `.NET 6.0` with WindowsDesktop workload:
```bash
dotnet workload install windowsdesktop
```

### Application won't run
**Check**:
1. .NET 6.0+ installed: `dotnet --version`
2. Building successfully: `dotnet build`
3. Using Windows/Linux/Mac with GUI support

### Compilation errors
**Try**:
```bash
dotnet clean
dotnet restore
dotnet build
```

## Next Steps

1. **Understand the code**: Read through ProductService.cs
2. **Explore patterns**: Check ARCHITECTURE.md for detailed explanation
3. **Add features**: Follow "Add a New Feature" section above
4. **Write tests**: Create unit tests for your changes
5. **Refactor**: Try switching to DatabaseRepository to practice
6. **Scale**: Add categories, user accounts, or audit logs

## Resources

- [Microsoft WinForms Documentation](https://docs.microsoft.com/en-us/dotnet/desktop/winforms/)
- [SOLID Principles](https://en.wikipedia.org/wiki/SOLID)
- [Design Patterns](https://refactoring.guru/design-patterns)
- [Dependency Injection in .NET](https://docs.microsoft.com/en-us/dotnet/core/extensions/dependency-injection)

## Questions or Issues?

Refer to:
1. README.md - General information
2. ARCHITECTURE.md - Design pattern details
3. Code comments - Inline documentation
4. Sample product data - InitializeSampleData() in InMemoryProductRepository

Enjoy exploring the codebase! This is professional, production-ready code that demonstrates best practices.
