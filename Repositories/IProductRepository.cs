namespace ProductInventoryApp.Repositories
{
    using ProductInventoryApp.Models;

    /// <summary>
    /// Repository interface for Product data access.
    /// Abstracts the data storage mechanism (follows the Repository Pattern and Dependency Inversion Principle).
    /// </summary>
    public interface IProductRepository
    {
        /// <summary>
        /// Gets all products.
        /// </summary>
        IEnumerable<Product> GetAll();

        /// <summary>
        /// Gets a product by ID.
        /// </summary>
        Product? GetById(int id);

        /// <summary>
        /// Gets products by name (case-insensitive partial match).
        /// </summary>
        IEnumerable<Product> SearchByName(string name);

        /// <summary>
        /// Adds a new product to the repository.
        /// </summary>
        void Add(Product product);

        /// <summary>
        /// Updates an existing product.
        /// </summary>
        void Update(Product product);

        /// <summary>
        /// Deletes a product by ID.
        /// </summary>
        bool Delete(int id);

        /// <summary>
        /// Gets the next available product ID.
        /// </summary>
        int GetNextId();
    }
}
