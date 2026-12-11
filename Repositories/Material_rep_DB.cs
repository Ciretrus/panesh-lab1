using System.Data;
using System.Globalization;
using JewelryWorkshop.Models;

namespace JewelryWorkshop.Repositories;

/// <summary>
/// Репозиторий для работы с сущностью Material в БД PostgreSQL (ЛР4).
/// Делегирует выполнение SQL-запросов Singleton-классу DatabaseConnection.
/// </summary>
public class Material_rep_DB
{
    private readonly DatabaseConnection _db;

    public Material_rep_DB(string? connectionString = null)
    {
        _db = string.IsNullOrWhiteSpace(connectionString)
            ? DatabaseConnection.GetInstance()
            : DatabaseConnection.GetInstance(connectionString);
    }

    public Material_rep_DB(DatabaseConnection db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    public Material? GetById(int id)
    {
        const string sql = """
            SELECT id, name, unit_price
            FROM materials
            WHERE id = @id;
            """;

        DataTable table = _db.ExecuteQuery(sql, new Dictionary<string, object?> { ["@id"] = id });
        return table.Rows.Count == 0 ? null : MapFromRow(table.Rows[0]);
    }

    public List<Material> GetAll()
    {
        const string sql = """
            SELECT id, name, unit_price
            FROM materials
            ORDER BY id;
            """;

        DataTable table = _db.ExecuteQuery(sql);
        var result = new List<Material>(table.Rows.Count);
        foreach (DataRow row in table.Rows)
        {
            result.Add(MapFromRow(row));
        }

        return result;
    }

    public Material Add(Material material)
    {
        ArgumentNullException.ThrowIfNull(material);

        const string sql = """
            INSERT INTO materials (name, unit_price)
            VALUES (@name, @unitPrice)
            RETURNING id;
            """;

        var parameters = new Dictionary<string, object?>
        {
            ["@name"] = material.Name,
            ["@unitPrice"] = material.UnitPrice
        };

        int newId = _db.ExecuteScalar<int>(sql, parameters);
        material.Id = newId;
        return material;
    }

    public bool ReplaceById(int id, Material updatedMaterial)
    {
        ArgumentNullException.ThrowIfNull(updatedMaterial);

        const string sql = """
            UPDATE materials
            SET name = @name,
                unit_price = @unitPrice
            WHERE id = @id;
            """;

        var parameters = new Dictionary<string, object?>
        {
            ["@id"] = id,
            ["@name"] = updatedMaterial.Name,
            ["@unitPrice"] = updatedMaterial.UnitPrice
        };

        int affected = _db.ExecuteNonQuery(sql, parameters);
        if (affected > 0)
        {
            updatedMaterial.Id = id;
            return true;
        }

        return false;
    }

    public bool DeleteById(int id)
    {
        const string sql = "DELETE FROM materials WHERE id = @id;";
        int affected = _db.ExecuteNonQuery(sql, new Dictionary<string, object?> { ["@id"] = id });
        return affected > 0;
    }

    public int GetCount()
    {
        const string sql = "SELECT COUNT(*) FROM materials;";
        return _db.ExecuteScalar<int>(sql);
    }

    private static Material MapFromRow(DataRow row)
    {
        int id = Convert.ToInt32(row["id"], CultureInfo.InvariantCulture);
        string name = Convert.ToString(row["name"], CultureInfo.InvariantCulture)!;
        decimal unitPrice = Convert.ToDecimal(row["unit_price"], CultureInfo.InvariantCulture);
        return new Material(id, name, unitPrice);
    }
}
