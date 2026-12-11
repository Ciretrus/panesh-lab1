namespace JewelryWorkshop.Models;

/// <summary>
/// Сущность "Заказ" на изготовление ювелирного изделия (ЛР4).
/// Связывает сущности Client, ProductType и Material, хранит вес, дату, статус и расчётную цену.
/// </summary>
public class Order : IEquatable<Order>
{
    public static readonly IReadOnlyList<string> AllowedStatuses = new[]
    {
        "Принят",
        "В работе",
        "Готов",
        "Выдан"
    };

    private int _id;
    private int _clientId;
    private int _productTypeId;
    private int _materialId;
    private DateOnly _orderDate;
    private decimal _weightGrams;
    private decimal _totalPrice;
    private string _status = "Принят";

    public Order(
        int id,
        int clientId,
        int productTypeId,
        int materialId,
        DateOnly orderDate,
        decimal weightGrams,
        decimal totalPrice,
        string status = "Принят")
    {
        Id = id;
        ClientId = clientId;
        ProductTypeId = productTypeId;
        MaterialId = materialId;
        OrderDate = orderDate;
        WeightGrams = weightGrams;
        TotalPrice = totalPrice;
        Status = status;
    }

    public int Id
    {
        get => _id;
        set
        {
            if (!IsValidId(value))
                throw new ArgumentException("ID заказа должен быть положительным числом.", nameof(value));
            _id = value;
        }
    }

    public int ClientId
    {
        get => _clientId;
        set
        {
            if (!IsValidId(value))
                throw new ArgumentException("ID клиента в заказе должен быть положительным числом.", nameof(value));
            _clientId = value;
        }
    }

    public int ProductTypeId
    {
        get => _productTypeId;
        set
        {
            if (!IsValidId(value))
                throw new ArgumentException("ID типа изделия в заказе должен быть положительным числом.", nameof(value));
            _productTypeId = value;
        }
    }

    public int MaterialId
    {
        get => _materialId;
        set
        {
            if (!IsValidId(value))
                throw new ArgumentException("ID материала в заказе должен быть положительным числом.", nameof(value));
            _materialId = value;
        }
    }

    public DateOnly OrderDate
    {
        get => _orderDate;
        set => _orderDate = value;
    }

    public decimal WeightGrams
    {
        get => _weightGrams;
        set
        {
            if (!IsValidWeightGrams(value))
                throw new ArgumentException("Вес изделия должен быть строго больше 0 г и не превышать 10000 г.", nameof(value));
            _weightGrams = decimal.Round(value, 3);
        }
    }

    public decimal TotalPrice
    {
        get => _totalPrice;
        set
        {
            if (!IsValidTotalPrice(value))
                throw new ArgumentException("Итоговая стоимость заказа должна быть строго больше 0.", nameof(value));
            _totalPrice = decimal.Round(value, 2);
        }
    }

    public string Status
    {
        get => _status;
        set
        {
            if (!IsValidStatus(value))
                throw new ArgumentException($"Недопустимый статус заказа. Допустимые значения: {string.Join(", ", AllowedStatuses)}.", nameof(value));
            _status = value.Trim();
        }
    }

    // --- Связанные объекты предметной области (заполняются при загрузке с JOIN) ---

    public ClientShort? Client { get; set; }
    public ProductType? ProductType { get; set; }
    public Material? Material { get; set; }

    // --- Бизнес-логика расчёта цены и статическая валидация ---

    /// <summary>
    /// Расчёт итоговой цены изделия: (вес в граммах × стоимость материала за единицу) + базовая стоимость работы.
    /// </summary>
    public static decimal CalculateTotalPrice(decimal weightGrams, decimal materialUnitPrice, decimal baseWorkPrice)
    {
        if (!IsValidWeightGrams(weightGrams))
            throw new ArgumentException("Вес изделия должен быть больше 0.", nameof(weightGrams));
        if (!Material.IsValidUnitPrice(materialUnitPrice))
            throw new ArgumentException("Цена материала должна быть больше 0.", nameof(materialUnitPrice));
        if (!ProductType.IsValidBaseWorkPrice(baseWorkPrice))
            throw new ArgumentException("Стоимость работы не может быть отрицательной.", nameof(baseWorkPrice));

        return decimal.Round((weightGrams * materialUnitPrice) + baseWorkPrice, 2);
    }

    public static bool IsValidId(int id) => id > 0;

    public static bool IsValidWeightGrams(decimal weightGrams) => weightGrams > 0 && weightGrams <= 10000m;

    public static bool IsValidTotalPrice(decimal totalPrice) => totalPrice > 0;

    public static bool IsValidStatus(string? status) =>
        !string.IsNullOrWhiteSpace(status) &&
        AllowedStatuses.Contains(status.Trim(), StringComparer.Ordinal);

    // --- Строковое представление и сравнение ---

    public override string ToString()
    {
        string clientText = Client?.ShortName ?? $"Client#{ClientId}";
        string typeText = ProductType?.Name ?? $"Type#{ProductTypeId}";
        string matText = Material?.Name ?? $"Material#{MaterialId}";
        return $"Заказ [ID={Id}]: {clientText} | {typeText} ({matText}, {WeightGrams:F3} г) | {TotalPrice:F2} руб. | {Status} ({OrderDate:yyyy-MM-dd})";
    }

    public bool Equals(Order? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;

        return Id == other.Id &&
               ClientId == other.ClientId &&
               ProductTypeId == other.ProductTypeId &&
               MaterialId == other.MaterialId &&
               OrderDate == other.OrderDate &&
               WeightGrams == other.WeightGrams &&
               TotalPrice == other.TotalPrice &&
               string.Equals(Status, other.Status, StringComparison.Ordinal);
    }

    public override bool Equals(object? obj) => Equals(obj as Order);

    public override int GetHashCode() =>
        HashCode.Combine(Id, ClientId, ProductTypeId, MaterialId, OrderDate, WeightGrams, TotalPrice, Status);

    public static bool operator ==(Order? left, Order? right)
    {
        if (left is null) return right is null;
        return left.Equals(right);
    }

    public static bool operator !=(Order? left, Order? right) => !(left == right);
}
