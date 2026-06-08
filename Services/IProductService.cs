namespace ProductInventoryApp.Services
{
    using ProductInventoryApp.Models;

    /// <summary>
    /// Service interface for product business logic.
    /// Provides a contract for product-related operations.
    /// Follows the Interface Segregation Principle and Single Responsibility Principle.
    /// </summary>
    public interface IProductService
    {
        /// <summary>
        /// Retrieves all products.
        /// </summary>
        IEnumerable<Product> GetAllProducts();

        /// <summary>
        /// Creates a new product with validation.
        /// </summary>
        Product CreateProduct(string name, string description, decimal price, int quantity);

        /// <summary>
        /// Searches for products by name.
        /// </summary>
        IEnumerable<Product> SearchProducts(string searchTerm);

        /// <summary>
        /// Updates an existing product.
        /// </summary>
        void UpdateProduct(int id, string name, string description, decimal price, int quantity);

        /// <summary>
        /// Deletes a product.
        /// </summary>
        bool DeleteProduct(int id);

        /// <summary>
        /// Gets a product by ID.
        /// </summary>
        Product? GetProductById(int id);
    }
}
