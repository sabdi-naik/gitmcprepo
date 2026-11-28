using System.Collections.Concurrent;
using System.ComponentModel;
using System.Text.Json;
using GitHubMcpServer.Models;
using ModelContextProtocol.Server;

namespace GitHubMcpServer.Tools;

[McpServerToolType]
public static class ProductTools
{
    private static readonly ConcurrentDictionary<int, Product> Products = new();
    private static int _nextId;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    [McpServerTool]
    [Description("Create a new product.")]
    public static string CreateProduct(
        [Description("Product name.")] string name,
        [Description("Product description.")] string description,
        [Description("Product price.")] decimal price,
        [Description("Quantity currently in stock.")] int stockQuantity)
    {
        ValidateProduct(name, price, stockQuantity);

        var product = new Product(
            Interlocked.Increment(ref _nextId),
            name.Trim(),
            description?.Trim() ?? string.Empty,
            price,
            stockQuantity);

        Products[product.Id] = product;
        return JsonSerializer.Serialize(product, JsonOptions);
    }

    [McpServerTool]
    [Description("Get all products.")]
    public static string GetProducts()
    {
        var products = Products.Values
            .OrderBy(product => product.Id)
            .ToArray();

        return JsonSerializer.Serialize(products, JsonOptions);
    }

    [McpServerTool]
    [Description("Get a product by ID.")]
    public static string GetProduct(
        [Description("The product ID.")] int id)
    {
        if (!Products.TryGetValue(id, out var product))
            throw new KeyNotFoundException($"Product with ID {id} was not found.");

        return JsonSerializer.Serialize(product, JsonOptions);
    }

    [McpServerTool]
    [Description("Update an existing product.")]
    public static string UpdateProduct(
        [Description("The product ID.")] int id,
        [Description("Product name.")] string name,
        [Description("Product description.")] string description,
        [Description("Product price.")] decimal price,
        [Description("Quantity currently in stock.")] int stockQuantity)
    {
        if (!Products.ContainsKey(id))
            throw new KeyNotFoundException($"Product with ID {id} was not found.");

        ValidateProduct(name, price, stockQuantity);

        var product = new Product(
            id,
            name.Trim(),
            description?.Trim() ?? string.Empty,
            price,
            stockQuantity);

        Products[id] = product;
        return JsonSerializer.Serialize(product, JsonOptions);
    }

    [McpServerTool]
    [Description("Delete a product by ID.")]
    public static string DeleteProduct(
        [Description("The product ID.")] int id)
    {
        if (!Products.TryRemove(id, out var product))
            throw new KeyNotFoundException($"Product with ID {id} was not found.");

        return JsonSerializer.Serialize(product, JsonOptions);
    }

    private static void ValidateProduct(string name, decimal price, int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));

        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");

        if (stockQuantity < 0)
            throw new ArgumentOutOfRangeException(nameof(stockQuantity), "Stock quantity cannot be negative.");
    }
}
