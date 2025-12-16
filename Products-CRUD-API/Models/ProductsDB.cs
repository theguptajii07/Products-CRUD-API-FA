namespace Products_CRUD_API.Models
{
    public class ProductsDB
    {
        public int Id { get; set; }      // primary key
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required decimal Price { get; set; }
        public required int StockQuantity { get; set; }
        public required bool isActive { get; set; }
        public DateTime CreatedAt_UTC { get; set; } = DateTime.UtcNow;
        public DateTime LastUpdatedAt_UTC { get; set; } = DateTime.UtcNow;

    }
}
