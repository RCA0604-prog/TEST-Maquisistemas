namespace SRP.Domain.Entities
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int StatusCode { get; set; }
        public int Stock { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public Product(string name, string description, int statusCode, int stock, decimal price)
        {
            ValidateProduct(name, statusCode, stock, price);

            Name = name;
            Description = description;
            StatusCode = statusCode;
            Stock = stock;
            Price = price;
            CreatedAt = DateTime.UtcNow;
        }

        public void Update(string name, string description, int statusCode, int stock, decimal price)
        {
            ValidateProduct(name, statusCode, stock, price);

            Name = name;
            Description = description;
            StatusCode = statusCode;
            Stock = stock;
            Price = price;
            UpdatedAt = DateTime.UtcNow;
        }

        private static void ValidateProduct(string name, int status, int stock, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("El nombre del producto es obligatorio.");
            if (stock <= 0)
                throw new ArgumentException("El stock debe ser mayor a 0.");
            if (price <= 0)
                throw new ArgumentException("El precio debe ser mayor a 0.");
            if (status != 0 && status != 1)
                throw new ArgumentException("El estado debe ser 0 (Inactivo) o 1 (Activo)", nameof(status));
        }

        public void SetIdForTesting(int id)
        {
            ProductId = id;
        }

    }
}