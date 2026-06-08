# Architecture & Design Patterns Documentation

## Overview

This document details the architectural decisions, design patterns, and SOLID principles implemented in the Product Inventory Management application.

## System Architecture

### Three-Layer Architecture

```
┌─────────────────────────────────────────────────────────┐
│                    PRESENTATION LAYER                   │
│  (UI Forms, User Interaction, Data Binding)             │
│  - MainForm.cs: Product listing and management           │
│  - AddEditProductForm.cs: Product creation/editing       │
└──────────────────┬──────────────────────────────────────┘
                   │ Depends on
                   ↓
┌─────────────────────────────────────────────────────────┐
│                    SERVICE LAYER                        │
│  (Business Logic, Validation, Orchestration)            │
│  - IProductService: Service contract                    │
│  - ProductService: Business logic implementation        │
└──────────────────┬──────────────────────────────────────┘
                   │ Depends on
                   ↓
┌─────────────────────────────────────────────────────────┐
│                  REPOSITORY LAYER                       │
│  (Data Access Abstraction, Persistence)                 │
│  - IProductRepository: Data access contract            │
│  - InMemoryProductRepository: In-memory storage         │
│  - [Future] DatabaseRepository                         │
└──────────────────┬──────────────────────────────────────┘
                   │ Uses
                   ↓
┌─────────────────────────────────────────────────────────┐
│                    DOMAIN LAYER                         │
│  (Business Entities, Validation)                        │
│  - Product: Domain model with self-validation          │
└─────────────────────────────────────────────────────────┘
```

## SOLID Principles Implementation

### 1. Single Responsibility Principle (SRP)

**Definition**: A class should have only one reason to change.

#### Product Class
```csharp
public class Product
{
    // RESPONSIBILITY: Represent a product with its properties
    // REASON TO CHANGE: Only if product structure changes
    public string Name { get; set; }
    public decimal Price { get; set; }
    // ... validation logic for properties
}
```
**Why SRP**: The Product class only knows how to validate and store product data. It doesn't know how to persist, search, or display itself.

#### ProductService Class
```csharp
public class ProductService : IProductService
{
    // RESPONSIBILITY: Coordinate business logic
    // REASON TO CHANGE: Only if business rules change
    public Product CreateProduct(string name, string description, 
                                decimal price, int quantity)
    {
        ValidateProductInput(name, price, quantity);
        var product = new Product(/*...*/);
        _repository.Add(product);
        return product;
    }
}
```
**Why SRP**: Service only handles business logic. It delegates data persistence to the repository.

#### InMemoryProductRepository Class
```csharp
public class InMemoryProductRepository : IProductRepository
{
    // RESPONSIBILITY: Manage product data storage and retrieval
    // REASON TO CHANGE: Only if storage mechanism changes
    public void Add(Product product)
    {
        lock (_lockObject)
        {
            _products.Add(product);
        }
    }
}
```
**Why SRP**: Repository only handles data access. It doesn't validate business rules or render UI.

### 2. Open/Closed Principle (OCP)

**Definition**: Software entities should be open for extension, closed for modification.

#### Implementation Through Interfaces
```csharp
// Closed for modification: Don't change this
public interface IProductRepository
{
    IEnumerable<Product> GetAll();
    void Add(Product product);
    // ... other methods
}

// Open for extension: Add new implementations
public class InMemoryProductRepository : IProductRepository { }
public class DatabaseProductRepository : IProductRepository { }
public class JsonFileRepository : IProductRepository { }
```

**Scenario**: Need database support? Add a new implementation, no need to modify `ProductService`:
```csharp
// Before: Container registered InMemoryProductRepository
// After: Simply change this line
container.Register<IProductRepository, DatabaseProductRepository>();
// ProductService works unchanged!
```

#### Benefit Over Modification
```csharp
// ❌ BAD: Violates OCP (closed for modification)
public class ProductService
{
    public void Add(Product product)
    {
        if (storageType == "Memory")
            memoryRepository.Add(product);
        else if (storageType == "Database")
            databaseRepository.Add(product);
        else if (storageType == "File")
            fileRepository.Add(product);
        // Every new storage type requires modification
    }
}

// ✅ GOOD: Follows OCP (open for extension, closed for modification)
public class ProductService
{
    private readonly IProductRepository _repository;
    public void Add(Product product)
    {
        _repository.Add(product);
        // No modification needed, just change registered implementation
    }
}
```

### 3. Liskov Substitution Principle (LSP)

**Definition**: Subtypes must be substitutable for their base types.

#### Correct Implementation
```csharp
// Any IProductRepository implementation can replace another
public class ProductService
{
    private readonly IProductRepository _repository;
    
    public ProductService(IProductRepository repository)
    {
        _repository = repository; // Accept any implementation
    }
}

// Both work identically from ProductService perspective
var service1 = new ProductService(new InMemoryProductRepository());
var service2 = new ProductService(new DatabaseProductRepository());
```

#### LSP Violation Example (What NOT to do)
```csharp
// ❌ BAD: Violates LSP
public class CachedDatabaseRepository : IProductRepository
{
    public void Add(Product product)
    {
        // Violates contract: Returns immediately without actually saving
        _cache.Add(product);
        // Forgets to call database
    }
}
// Now ProductService behavior changes unpredictably!
```

### 4. Interface Segregation Principle (ISP)

**Definition**: Clients shouldn't depend on interfaces they don't use.

#### Good Segregation
```csharp
// ✅ Focused interfaces
public interface IProductService
{
    IEnumerable<Product> GetAllProducts();
    Product CreateProduct(string name, string description, 
                         decimal price, int quantity);
    // Only product-related operations
}

public interface IProductRepository
{
    IEnumerable<Product> GetAll();
    void Add(Product product);
    // Only data access operations
}
```

#### ISP Violation Example
```csharp
// ❌ BAD: Fat interface with unrelated methods
public interface IProductManager
{
    // Product operations
    IEnumerable<Product> GetAllProducts();
    void CreateProduct(/*...*/);
    
    // User operations (not related!)
    void CreateUser(/*...*/);
    IEnumerable<User> GetAllUsers();
    
    // Order operations (not related!)
    void CreateOrder(/*...*/);
    
    // Clients must implement all, even if they only need products
}
```

### 5. Dependency Inversion Principle (DIP)

**Definition**: High-level modules shouldn't depend on low-level modules. Both should depend on abstractions.

#### Correct Dependency Flow
```csharp
// High-level module (UI)
public partial class MainForm : Form
{
    private readonly IProductService _productService; // Depends on abstraction
    
    public MainForm(IProductService productService) // Injection
    {
        _productService = productService;
    }
}

// Abstraction
public interface IProductService
{
    IEnumerable<Product> GetAllProducts();
    // ...
}

// Low-level module
public class ProductService : IProductService
{
    private readonly IProductRepository _repository; // Depends on abstraction
    
    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }
}

// Lowest-level module
public interface IProductRepository { }
public class InMemoryProductRepository : IProductRepository { }
```

**Dependency Graph** (Points toward abstraction):
```
MainForm ──→ IProductService ←── ProductService
                                        ↓
                                  IProductRepository ←── InMemoryProductRepository
```

#### DIP Violation (What NOT to do)
```csharp
// ❌ BAD: Direct dependency on concrete classes
public class MainForm : Form
{
    private InMemoryProductRepository _repository; // Tight coupling!
    
    public MainForm()
    {
        _repository = new InMemoryProductRepository(); // Hard to test, inflexible
    }
}

// If you want to switch to database:
// 1. Modify MainForm constructor
// 2. Change reference type
// 3. Update instantiation
// 4. Fix all compilation errors
// 5. Potential runtime errors
```

## Design Patterns Used

### 1. Repository Pattern

**Purpose**: Abstract data access logic from business logic

**Implementation**:
```
┌─────────────────────────────────────────┐
│ IProductRepository (Contract)           │
│ - GetAll()                              │
│ - SearchByName()                        │
│ - Add(Product)                          │
│ - Update(Product)                       │
│ - Delete(int)                           │
└─────────────────────────────────────────┘
           ↑               ↑
      Implemented   Implemented
           |               |
┌──────────────────┐  ┌──────────────────────┐
│ InMemoryProduct  │  │ DatabaseProduct      │
│ Repository       │  │ Repository           │
│ (Using List)     │  │ (Future: Using SQL)  │
└──────────────────┘  └──────────────────────┘
```

**Benefits**:
- Isolates data access code
- Easy to mock for testing
- Simple to switch between implementations
- Centralized data validation logic

**Example Usage**:
```csharp
// Repository abstracts WHERE data comes from
IProductRepository repo = new InMemoryProductRepository();
var products = repo.GetAll(); // Could be from memory, database, file, or API

// Change implementation, same code works:
repo = new DatabaseProductRepository(connectionString);
var products = repo.GetAll(); // Same interface, different source
```

### 2. Service/Facade Pattern

**Purpose**: Provide a simplified interface to complex subsystems

**Implementation**:
```
┌──────────────────────────────────────┐
│  ProductService (Facade)             │
│  Orchestrates business logic          │
│  - Coordinates validation             │
│  - Calls repository                   │
│  - Enforces business rules            │
└──────────────────────────────────────┘
        │                │
        ↓                ↓
    Product         IProductRepository
    Validation         Access
```

**Benefits**:
- Simplifies client code
- Encapsulates complexity
- Single point for business rule enforcement
- Transaction management

**Example**:
```csharp
// Without Service: Client handles everything
var product = new Product();
product.Name = "Laptop";
if (string.IsNullOrEmpty(product.Name)) { /* error */ }
if (product.Price < 0) { /* error */ }
repository.Add(product);

// With Service: Simplified interface
var product = service.CreateProduct("Laptop", "...", 999.99m, 10);
// All validation and logic handled internally
```

### 3. Dependency Injection (Constructor Injection)

**Purpose**: Provide dependencies externally rather than creating them internally

**Implementation**:
```csharp
// Constructor accepts dependencies
public class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    
    // Dependency is injected
    public ProductService(IProductRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }
}

// Usage
var repo = new InMemoryProductRepository();
var service = new ProductService(repo);
```

**Benefits**:
- Loose coupling
- Easy testing with mocks
- Clear dependencies
- Flexible configuration

**Testing Example**:
```csharp
[TestMethod]
public void CreateProduct_ValidData_CallsRepository()
{
    // Arrange: Create mock
    var mockRepository = new Mock<IProductRepository>();
    var service = new ProductService(mockRepository.Object);
    
    // Act
    service.CreateProduct("Test", "Desc", 99.99m, 10);
    
    // Assert: Verify repository was called
    mockRepository.Verify(r => r.Add(It.IsAny<Product>()), Times.Once);
}
```

### 4. Service Locator Pattern (Dependency Container)

**Purpose**: Centralize object creation and dependency wiring

**Implementation**:
```csharp
// Simple container
public class SimpleServiceContainer
{
    private Dictionary<Type, Type> _registrations = new();
    
    public void Register<TInterface, TImplementation>()
        where TImplementation : TInterface, new()
    {
        _registrations[typeof(TInterface)] = typeof(TImplementation);
    }
    
    public T Resolve<T>() where T : class
    {
        // Automatically create instances with dependencies
        var implementationType = _registrations[typeof(T)];
        return (T)Activator.CreateInstance(implementationType);
    }
}

// Usage in Program.cs
var container = new SimpleServiceContainer();
container.Register<IProductRepository, InMemoryProductRepository>();
container.Register<IProductService, ProductService>();
var mainForm = container.Resolve<MainForm>(); // All dependencies wired automatically
```

**Benefits**:
- Centralized configuration
- Automatic dependency resolution
- Easy to switch implementations
- Foundation for larger IoC containers

## Data Flow Example

### Adding a Product

```
1. USER INTERACTION
   MainForm.AddProductButton_Click()
   ├─ Create AddEditProductForm
   └─ Show dialog

2. FORM VALIDATION
   AddEditProductForm.ValidateInput()
   ├─ Check name not empty
   ├─ Check price >= 0
   └─ Check quantity >= 0

3. SERVICE LAYER
   ProductService.CreateProduct()
   ├─ Validate input again (belt and suspenders)
   ├─ Create Product instance
   ├─ Repository.GetNextId()
   └─ Repository.Add(product)

4. REPOSITORY LAYER
   InMemoryProductRepository.Add()
   ├─ Check product doesn't exist
   ├─ Add to internal list
   └─ Return

5. UPDATE UI
   MainForm.LoadProducts()
   ├─ Repository.GetAll()
   ├─ Bind to DataGridView
   └─ Show success message
```

## Thread Safety

The repository uses thread-safe operations:

```csharp
public class InMemoryProductRepository : IProductRepository
{
    private readonly object _lockObject = new();
    
    public void Add(Product product)
    {
        lock (_lockObject) // Thread-safe
        {
            _products.Add(product);
        }
    }
}
```

**Why**: Prevents race conditions if multiple threads access data simultaneously.

## Validation Strategy

### Multi-Layer Validation

```
UI Layer Validation (Client-side)
    ↓ User types in form
    ↓ Real-time feedback
    ↓
Service Layer Validation (Server-side)
    ↓ Business rule enforcement
    ↓ Prevents invalid data
    ↓
Repository Layer Validation (Data integrity)
    ↓ Duplicate checks
    ↓ Reference integrity
```

**Example**:
```csharp
// UI validation
private void IntegerTextBox_KeyPress(object sender, KeyPressEventArgs e)
{
    if (!char.IsDigit(e.KeyChar)) e.Handled = true;
}

// Service validation
public Product CreateProduct(string name, string description, 
                           decimal price, int quantity)
{
    ValidateProductInput(name, price, quantity); // Business validation
    // ...
}

// Repository validation
public void Add(Product product)
{
    if (_products.Any(p => p.Id == product.Id))
        throw new InvalidOperationException("Product exists");
}
```

## Future Scalability

### Adding Database Support

```csharp
// Step 1: Create new repository
public class SqlServerProductRepository : IProductRepository
{
    private readonly string _connectionString;
    
    public SqlServerProductRepository(string connectionString)
    {
        _connectionString = connectionString;
    }
    
    public IEnumerable<Product> GetAll()
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            // SQL implementation
        }
    }
    
    // ... other methods
}

// Step 2: Register in container
container.Register<IProductRepository, SqlServerProductRepository>();

// Step 3: That's it! All other code remains unchanged
// ProductService doesn't care about implementation
// MainForm doesn't care about implementation
```

### Adding Caching Layer

```csharp
public class CachedProductRepository : IProductRepository
{
    private readonly IProductRepository _innerRepository;
    private readonly IMemoryCache _cache;
    
    public CachedProductRepository(IProductRepository innerRepository, IMemoryCache cache)
    {
        _innerRepository = innerRepository;
        _cache = cache;
    }
    
    public IEnumerable<Product> GetAll()
    {
        // Check cache first
        if (_cache.TryGetValue("all_products", out var cached))
            return (IEnumerable<Product>)cached;
        
        // Fall back to repository
        var products = _innerRepository.GetAll();
        _cache.Set("all_products", products, TimeSpan.FromHours(1));
        return products;
    }
}

// Register
container.Register<IProductRepository>(
    new CachedProductRepository(
        new InMemoryProductRepository(),
        new MemoryCache()
    )
);
```

## Summary

This architecture provides:

✅ **Maintainability**: Clear separation of concerns
✅ **Testability**: All dependencies can be mocked
✅ **Flexibility**: Easy to extend with new features
✅ **Scalability**: Foundation for growth
✅ **Readability**: Self-documenting code structure
✅ **Professional**: Enterprise-level practices

The codebase serves as an excellent reference for building robust, professional C# applications.
