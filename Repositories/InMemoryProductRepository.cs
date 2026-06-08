namespace ProductInventoryApp.Repositories
{
    using ProductInventoryApp.Models;

    /// <summary>
    /// In-memory implementation of the Product Repository.
    /// Uses a List for storage - suitable for demonstration and testing.
    /// Implements the Repository Pattern for data access abstraction.
    /// </summary>
    public class InMemoryProductRepository : IProductRepository
    {
        private readonly List<Product> _products;
        private int _nextId = 1;
        private readonly object _lockObject = new();

        public InMemoryProductRepository()
        {
            _products = new List<Product>();
            // Initialize with sample data
            InitializeSampleData();
        }

        public IEnumerable<Product> GetAll()
        {
            lock (_lockObject)
            {
                return _products.OrderBy(p => p.Id).ToList();
            }
        }

        public Product? GetById(int id)
        {
            lock (_lockObject)
            {
                return _products.FirstOrDefault(p => p.Id == id);
            }
        }

        public IEnumerable<Product> SearchByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return GetAll();

            lock (_lockObject)
            {
                return _products
                    .Where(p => p.Name.IndexOf(name.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)
                    .OrderBy(p => p.Name)
                    .ToList();
            }
        }

        public void Add(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            lock (_lockObject)
            {
                if (_products.Any(p => p.Id == product.Id))
                    throw new InvalidOperationException($"A product with ID {product.Id} already exists.");

                _products.Add(product);
            }
        }

        public void Update(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            lock (_lockObject)
            {
                var existingProduct = _products.FirstOrDefault(p => p.Id == product.Id);
                if (existingProduct == null)
                    throw new InvalidOperationException($"Product with ID {product.Id} not found.");

                existingProduct.Name = product.Name;
                existingProduct.Description = product.Description;
                existingProduct.Price = product.Price;
                existingProduct.Quantity = product.Quantity;
            }
        }

        public bool Delete(int id)
        {
            lock (_lockObject)
            {
                var product = _products.FirstOrDefault(p => p.Id == id);
                if (product == null)
                    return false;

                _products.Remove(product);
                return true;
            }
        }

        public int GetNextId()
        {
            lock (_lockObject)
            {
                return _nextId++;
            }
        }

        private void InitializeSampleData()
        {
            var sampleProducts = new[]
            {
                new Product(GetNextId(), "Laptop", "High-performance laptop for professionals", 1299.99m, 15),
                new Product(GetNextId(), "Wireless Mouse", "Ergonomic wireless mouse with USB receiver", 29.99m, 50),
                new Product(GetNextId(), "USB-C Cable", "High-quality USB-C charging and data cable", 19.99m, 100),
                new Product(GetNextId(), "Monitor 4K", "27-inch 4K UHD display with HDR support", 499.99m, 8),
                new Product(GetNextId(), "Mechanical Keyboard", "RGB mechanical keyboard with custom switches", 149.99m, 25),
            };

            foreach (var product in sampleProducts)
            {
                _products.Add(product);
            }
        }
    }
}
