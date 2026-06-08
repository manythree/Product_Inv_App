namespace ProductInventoryApp.Services
{
    using ProductInventoryApp.Models;
    using ProductInventoryApp.Repositories;

    /// <summary>
    /// Service implementation for product business logic.
    /// Handles validation and delegates data access to the repository.
    /// Follows the Single Responsibility and Dependency Inversion Principles.
    /// </summary>
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return _repository.GetAll();
        }

        public Product CreateProduct(string name, string description, decimal price, int quantity)
        {
            ValidateProductInput(name, price, quantity);

            var product = new Product(
                _repository.GetNextId(),
                name,
                description,
                price,
                quantity
            );

            _repository.Add(product);
            return product;
        }

        public IEnumerable<Product> SearchProducts(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAllProducts();

            return _repository.SearchByName(searchTerm.Trim());
        }

        public void UpdateProduct(int id, string name, string description, decimal price, int quantity)
        {
            ValidateProductInput(name, price, quantity);

            var product = _repository.GetById(id);
            if (product == null)
                throw new InvalidOperationException($"Product with ID {id} not found.");

            var updatedProduct = new Product(id, name, description, price, quantity);
            _repository.Update(updatedProduct);
        }

        public bool DeleteProduct(int id)
        {
            return _repository.Delete(id);
        }

        public Product? GetProductById(int id)
        {
            return _repository.GetById(id);
        }

        private void ValidateProductInput(string name, decimal price, int quantity)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be empty.", nameof(name));

            if (price < 0)
                throw new ArgumentException("Product price cannot be negative.", nameof(price));

            if (quantity < 0)
                throw new ArgumentException("Product quantity cannot be negative.", nameof(quantity));
        }
    }
}
