namespace ProductInventoryApp.Models
{
    /// <summary>
    /// Represents a product in the inventory system.
    /// This is a simple domain model following SOLID principles.
    /// </summary>
    public class Product
    {
        private int _id;
        private string _name;
        private string _description;
        private decimal _price;
        private int _quantity;

        public int Id
        {
            get => _id;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Product ID cannot be negative.");
                _id = value;
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Product name cannot be empty.");
                _name = value.Trim();
            }
        }

        public string Description
        {
            get => _description;
            set => _description = value ?? string.Empty;
        }

        public decimal Price
        {
            get => _price;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Product price cannot be negative.");
                _price = value;
            }
        }

        public int Quantity
        {
            get => _quantity;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Product quantity cannot be negative.");
                _quantity = value;
            }
        }

        public Product() { }

        public Product(int id, string name, string description, decimal price, int quantity)
        {
            Id = id;
            Name = name;
            Description = description;
            Price = price;
            Quantity = quantity;
        }

        public override string ToString()
        {
            return $"{Name} - ${Price:F2} (Qty: {Quantity})";
        }
    }
}
