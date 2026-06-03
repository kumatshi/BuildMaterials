using Npgsql;
using BuildMaterials.Models;

namespace BuildMaterials.Services;

public static class ProductRepository
{
    public static async Task<List<ProductItem>> GetAllProductsAsync()
    {
        const string sql = """
            SELECT id, article, name, unit, price, supplier, manufacturer, category,
                   discount_percent, quantity_in_stock, COALESCE(description, ''), COALESCE(image_file, '')
            FROM products
            ORDER BY name
            """;

        var items = new List<ProductItem>();
        await using var connection = DatabaseHelper.CreateConnection();
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            items.Add(MapToProduct(reader));
        return items;
    }

    public static async Task SaveProductAsync(ProductItem product)
    {
        if (product.Id == 0)
        {
            const string insertSql = """
                INSERT INTO products (article, name, unit, price, supplier, manufacturer, category,
                    discount_percent, quantity_in_stock, description, image_file)
                VALUES (@code, @title, @unit, @cost, @vendor, @producer, @group,
                    @sale, @stock, @details, @image)
                """;
            await ExecuteProductCommandAsync(insertSql, product);
        }
        else
        {
            const string updateSql = """
                UPDATE products SET article=@code, name=@title, unit=@unit, price=@cost,
                    supplier=@vendor, manufacturer=@producer, category=@group,
                    discount_percent=@sale, quantity_in_stock=@stock,
                    description=@details, image_file=@image
                WHERE id=@id
                """;
            await ExecuteProductCommandAsync(updateSql, product);
        }
    }

    public static async Task DeleteProductAsync(int id)
    {
        await using var connection = DatabaseHelper.CreateConnection();
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand("DELETE FROM products WHERE id=@id", connection);
        command.Parameters.AddWithValue("id", id);
        await command.ExecuteNonQueryAsync();
    }

    private static async Task ExecuteProductCommandAsync(string sql, ProductItem product)
    {
        await using var connection = DatabaseHelper.CreateConnection();
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("code", product.Code);
        command.Parameters.AddWithValue("title", product.Title);
        command.Parameters.AddWithValue("unit", product.MeasureUnit);
        command.Parameters.AddWithValue("cost", product.Cost);
        command.Parameters.AddWithValue("vendor", product.Vendor);
        command.Parameters.AddWithValue("producer", product.Producer);
        command.Parameters.AddWithValue("group", product.Group);
        command.Parameters.AddWithValue("sale", product.SalePercent);
        command.Parameters.AddWithValue("stock", product.StockQuantity);
        command.Parameters.AddWithValue("details", product.Details);
        command.Parameters.AddWithValue("image", product.ImageFilename);
        if (product.Id > 0)
            command.Parameters.AddWithValue("id", product.Id);
        await command.ExecuteNonQueryAsync();
    }

    private static ProductItem MapToProduct(NpgsqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Code = reader.GetString(1),
        Title = reader.GetString(2),
        MeasureUnit = reader.GetString(3),
        Cost = reader.GetDecimal(4),
        Vendor = reader.GetString(5),
        Producer = reader.GetString(6),
        Group = reader.GetString(7),
        SalePercent = reader.GetInt32(8),
        StockQuantity = reader.GetInt32(9),
        Details = reader.GetString(10),
        ImageFilename = reader.GetString(11)
    };
}