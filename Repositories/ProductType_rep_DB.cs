using System.Data;
using System.Globalization;
using JewelryWorkshop.Models;

namespace JewelryWorkshop.Repositories;

/// <summary>
/// Репозиторий для работы с сущностью ProductType в БД PostgreSQL (ЛР4).
/// Делегирует выполнение SQL-запросов Singleton-классу DatabaseConnection.
/// </summary>
public class ProductType_rep_DB
{
    private readonly DatabaseConnection _db;

    public ProductType_rep_DB(string? connectionString = null)
    {
        _db = string.IsNullOrWhiteSpace(connectionString)
            ? DatabaseConnection.GetInstance()
            : DatabaseConnection.GetInstance(connectionString);
    }

    public ProductType_rep_DB(DatabaseConnection db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    public ProductType? GetById(int id)
    {
        const string sql = """
            SELECT id, name, base_work_price
            FROM product_types
            WHERE id = @id;
            """;

        DataTable table = _db.ExecuteQuery(sql, new Dictionary<string, object?> { ["@id"] = id });
        return table.Rows.Count == 0 ? null : MapFromRow(table.Rows[0]);
    }

    public List<ProductType> GetAll()
    {
        const string sql = """
            SELECT id, name, base_work_price
            FROM product_types
            ORDER BY id;
            """;

        DataTable table = _db.ExecuteQuery(sql);
        var result = new List<ProductType>(table.Rows.Count);
        foreach (DataRow row in table.Rows)
        {
            result.Add(MapFromRow(row));
        }

        return result;
    }

    public ProductType Add(ProductType productType)
    {
        ArgumentNullException.ThrowIfNull(productType);

        const string sql = """
            INSERT INTO product_types (name, base_work_price)
            VALUES (@name, @baseWorkPrice)
            RETURNING id;
            """;

        var parameters = new Dictionary<string, object?>
        {
            ["@name"] = productType.Name,
            ["@baseWorkPrice"] = productType.BaseWorkPrice
        };

        int newId = _db.ExecuteScalar<int>(sql, parameters);
        productType.Id = newId;
        return productType;
    }

    public bool ReplaceById(int id, ProductType updatedProductType)
    {
        ArgumentNullException.ThrowIfNull(updatedProductType);

        const string sql = """
            UPDATE product_types
            SET name = @name,
                base_work_price = @baseWorkPrice
            WHERE id = @id;
            """;

        var parameters = new Dictionary<string, object?>
        {
            ["@id"] = id,
            ["@name"] = updatedProductType.Name,
            ["@baseWorkPrice"] = updatedProductType.BaseWorkPrice
        };

        int affected = _db.ExecuteNonQuery(sql, parameters);
        if (affected > 0)
        {
            updatedProductType.Id = id;
            return true;
        }

        return false;
    }

    public bool DeleteById(int id)
    {
        const string sql = "DELETE FROM product_types WHERE id = @id;";
        int affected = _db.ExecuteNonQuery(sql, new Dictionary<string, object?> { ["@id"] = id });
        return affected > 0;
    }

    public int GetCount()
    {
        const string sql = "SELECT COUNT(*) FROM product_types;";
        return _db.ExecuteScalar<int>(sql);
    }

    private static ProductType MapFromRow(DataRow row)
    {
        int id = Convert.ToInt32(row["id"], CultureInfo.InvariantCulture);
        string name = Convert.ToString(row["name"], CultureInfo.InvariantCulture)!;
        decimal baseWorkPrice = Convert.ToDecimal(row["base_work_price"], CultureInfo.InvariantCulture);
        return new ProductType(id, name, baseWorkPrice);
    }
}
