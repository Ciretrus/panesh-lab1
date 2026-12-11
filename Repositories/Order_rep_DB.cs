using System.Data;
using System.Globalization;
using JewelryWorkshop.Models;

namespace JewelryWorkshop.Repositories;

/// <summary>
/// Репозиторий для работы с сущностью Order (заказы ювелирной мастерской) в БД PostgreSQL (ЛР4).
/// Делегирует выполнение SQL-запросов Singleton-классу DatabaseConnection и подгружает связанные сущности через JOIN.
/// </summary>
public class Order_rep_DB
{
    private readonly DatabaseConnection _db;

    public Order_rep_DB(string? connectionString = null)
    {
        _db = string.IsNullOrWhiteSpace(connectionString)
            ? DatabaseConnection.GetInstance()
            : DatabaseConnection.GetInstance(connectionString);
    }

    public Order_rep_DB(DatabaseConnection db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    public Order? GetById(int id)
    {
        const string sql = """
            SELECT
                o.id, o.client_id, o.product_type_id, o.material_id,
                o.order_date, o.weight_grams, o.total_price, o.status,
                c.last_name, c.first_name, c.middle_name, c.phone, c.passport_series_number,
                pt.name AS product_type_name, pt.base_work_price,
                m.name AS material_name, m.unit_price
            FROM orders o
            JOIN clients c ON c.id = o.client_id
            JOIN product_types pt ON pt.id = o.product_type_id
            JOIN materials m ON m.id = o.material_id
            WHERE o.id = @id;
            """;

        DataTable table = _db.ExecuteQuery(sql, new Dictionary<string, object?> { ["@id"] = id });
        return table.Rows.Count == 0 ? null : MapFromRow(table.Rows[0]);
    }

    public List<Order> GetAll(string sortBy = "id")
    {
        string orderByClause = sortBy switch
        {
            "date" => "ORDER BY o.order_date DESC, o.id DESC",
            "price" => "ORDER BY o.total_price DESC, o.id DESC",
            "status" => "ORDER BY o.status, o.id",
            _ => "ORDER BY o.id"
        };

        string sql = $"""
            SELECT
                o.id, o.client_id, o.product_type_id, o.material_id,
                o.order_date, o.weight_grams, o.total_price, o.status,
                c.last_name, c.first_name, c.middle_name, c.phone, c.passport_series_number,
                pt.name AS product_type_name, pt.base_work_price,
                m.name AS material_name, m.unit_price
            FROM orders o
            JOIN clients c ON c.id = o.client_id
            JOIN product_types pt ON pt.id = o.product_type_id
            JOIN materials m ON m.id = o.material_id
            {orderByClause};
            """;

        DataTable table = _db.ExecuteQuery(sql);
        var result = new List<Order>(table.Rows.Count);
        foreach (DataRow row in table.Rows)
        {
            result.Add(MapFromRow(row));
        }

        return result;
    }

    public Order Add(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        const string sql = """
            INSERT INTO orders (client_id, product_type_id, material_id, order_date, weight_grams, total_price, status)
            VALUES (@clientId, @productTypeId, @materialId, @orderDate, @weightGrams, @totalPrice, @status)
            RETURNING id;
            """;

        int newId = _db.ExecuteScalar<int>(sql, CreateParameters(order));
        order.Id = newId;
        return order;
    }

    public bool ReplaceById(int id, Order updatedOrder)
    {
        ArgumentNullException.ThrowIfNull(updatedOrder);

        const string sql = """
            UPDATE orders
            SET client_id = @clientId,
                product_type_id = @productTypeId,
                material_id = @materialId,
                order_date = @orderDate,
                weight_grams = @weightGrams,
                total_price = @totalPrice,
                status = @status
            WHERE id = @id;
            """;

        var parameters = CreateParameters(updatedOrder);
        parameters["@id"] = id;

        int affected = _db.ExecuteNonQuery(sql, parameters);
        if (affected > 0)
        {
            updatedOrder.Id = id;
            return true;
        }

        return false;
    }

    public bool DeleteById(int id)
    {
        const string sql = "DELETE FROM orders WHERE id = @id;";
        int affected = _db.ExecuteNonQuery(sql, new Dictionary<string, object?> { ["@id"] = id });
        return affected > 0;
    }

    public int GetCount()
    {
        const string sql = "SELECT COUNT(*) FROM orders;";
        return _db.ExecuteScalar<int>(sql);
    }

    private static Dictionary<string, object?> CreateParameters(Order order)
    {
        return new Dictionary<string, object?>
        {
            ["@clientId"] = order.ClientId,
            ["@productTypeId"] = order.ProductTypeId,
            ["@materialId"] = order.MaterialId,
            ["@orderDate"] = order.OrderDate.ToDateTime(TimeOnly.MinValue),
            ["@weightGrams"] = order.WeightGrams,
            ["@totalPrice"] = order.TotalPrice,
            ["@status"] = order.Status
        };
    }

    private static Order MapFromRow(DataRow row)
    {
        int id = Convert.ToInt32(row["id"], CultureInfo.InvariantCulture);
        int clientId = Convert.ToInt32(row["client_id"], CultureInfo.InvariantCulture);
        int productTypeId = Convert.ToInt32(row["product_type_id"], CultureInfo.InvariantCulture);
        int materialId = Convert.ToInt32(row["material_id"], CultureInfo.InvariantCulture);
        DateOnly orderDate = row["order_date"] is DateOnly dateOnly
            ? dateOnly
            : DateOnly.FromDateTime(Convert.ToDateTime(row["order_date"], CultureInfo.InvariantCulture));
        decimal weightGrams = Convert.ToDecimal(row["weight_grams"], CultureInfo.InvariantCulture);
        decimal totalPrice = Convert.ToDecimal(row["total_price"], CultureInfo.InvariantCulture);
        string status = Convert.ToString(row["status"], CultureInfo.InvariantCulture)!;

        string lastName = Convert.ToString(row["last_name"], CultureInfo.InvariantCulture)!;
        string firstName = Convert.ToString(row["first_name"], CultureInfo.InvariantCulture)!;
        string? middleName = row.IsNull("middle_name") ? null : Convert.ToString(row["middle_name"], CultureInfo.InvariantCulture);
        string phone = Convert.ToString(row["phone"], CultureInfo.InvariantCulture)!;
        string passport = Convert.ToString(row["passport_series_number"], CultureInfo.InvariantCulture)!;

        string shortName = !string.IsNullOrWhiteSpace(middleName)
            ? $"{lastName} {char.ToUpperInvariant(firstName[0])}. {char.ToUpperInvariant(middleName[0])}."
            : $"{lastName} {char.ToUpperInvariant(firstName[0])}.";

        string productTypeName = Convert.ToString(row["product_type_name"], CultureInfo.InvariantCulture)!;
        decimal baseWorkPrice = Convert.ToDecimal(row["base_work_price"], CultureInfo.InvariantCulture);

        string materialName = Convert.ToString(row["material_name"], CultureInfo.InvariantCulture)!;
        decimal unitPrice = Convert.ToDecimal(row["unit_price"], CultureInfo.InvariantCulture);

        return new Order(id, clientId, productTypeId, materialId, orderDate, weightGrams, totalPrice, status)
        {
            Client = new ClientShort(clientId, shortName, phone, passport),
            ProductType = new ProductType(productTypeId, productTypeName, baseWorkPrice),
            Material = new Material(materialId, materialName, unitPrice)
        };
    }
}
