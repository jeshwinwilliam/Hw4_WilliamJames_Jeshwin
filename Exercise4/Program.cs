// Exercise 4: Classes and Objects
// Jeshwin William James
// CSCI 6323 - Spring 2026

Console.WriteLine("=== Exercise 4: Classes and Objects ===");
Console.WriteLine();

var inventory = new ProductInventory();

inventory.AddProduct(new Product
{
    Id = 1,
    Name = "Laptop",
    Price = 999.99m,
    Stock = 5,
    Category = "Electronics"
});

inventory.AddProduct(new Product
{
    Id = 2,
    Name = "Mouse",
    Price = 24.99m,
    Stock = 15,
    Category = "Electronics"
});

inventory.AddProduct(new Product
{
    Id = 3,
    Name = "Desk Chair",
    Price = 199.99m,
    Stock = 0,
    Category = "Furniture"
});

inventory.AddProduct(new Product
{
    Id = 4,
    Name = "Monitor",
    Price = 299.99m,
    Stock = 8,
    Category = "Electronics"
});

Console.WriteLine("=== Product Inventory ===");
inventory.DisplayAllProducts();
Console.WriteLine();

Console.WriteLine("=== Search by ID ===");
var product = inventory.GetProductById(2);
if (product != null)
{
    product.DisplayInfo();
}
Console.WriteLine();

Console.WriteLine("=== Electronics Category ===");
var electronics = inventory.GetProductsByCategory("Electronics");
Console.WriteLine($"Found {electronics.Count} electronics:");
foreach (var p in electronics)
{
    Console.WriteLine($"  - {p.Name}: ${p.Price}");
}
Console.WriteLine();

Console.WriteLine("=== In-Stock Products ===");
var inStock = inventory.GetInStockProducts();
Console.WriteLine($"Found {inStock.Count} products in stock:");
foreach (var p in inStock)
{
    Console.WriteLine($"  - {p.Name} ({p.Stock} available)");
}
Console.WriteLine();

Console.WriteLine("=== Inventory Statistics ===");
decimal totalValue = inventory.CalculateTotalValue();
Console.WriteLine($"Total inventory value: ${totalValue:N2}");
Console.WriteLine($"Total products: {inventory.GetProductCount()}");
Console.WriteLine($"Average price: ${inventory.GetAveragePrice():N2}");

// ============================================
// Product Class Definition
// ============================================
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string Category { get; set; } = string.Empty;

    public bool IsInStock => Stock > 0;

    public void DisplayInfo()
    {
        Console.WriteLine($"Product #{Id}: {Name}");
        Console.WriteLine($"  Price: ${Price}");
        Console.WriteLine($"  Stock: {Stock} units");
        Console.WriteLine($"  Category: {Category}");
        Console.WriteLine($"  Status: {(IsInStock ? "In Stock" : "Out of Stock")}");
    }
}

// ============================================
// ProductInventory Class Definition
// ============================================
public class ProductInventory
{
    private readonly List<Product> _products = new();

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public Product? GetProductById(int id)
    {
        return _products.FirstOrDefault(p => p.Id == id);
    }

    public List<Product> GetProductsByCategory(string category)
    {
        return _products
            .Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Product> GetInStockProducts()
    {
        return _products.Where(p => p.IsInStock).ToList();
    }

    public void DisplayAllProducts()
    {
        foreach (var p in _products)
        {
            Console.WriteLine($"#{p.Id} - {p.Name} (${p.Price}) - Stock: {p.Stock}");
        }
    }

    public decimal CalculateTotalValue()
    {
        return _products.Sum(p => p.Price * p.Stock);
    }

    public int GetProductCount()
    {
        return _products.Count;
    }

    public decimal GetAveragePrice()
    {
        return _products.Count > 0 ? _products.Average(p => p.Price) : 0;
    }
}
