namespace JewelryWorkshop.Models;

/// <summary>
/// Сущность "Тип изделия" ювелирной мастерской (кольца, серьги, броши, браслеты и т.д.) (ЛР4).
/// Обеспечивает полную инкапсуляцию и валидацию полей.
/// </summary>
public class ProductType : IEquatable<ProductType>
{
    private int _id;
    private string _name = string.Empty;
    private decimal _baseWorkPrice;

    public ProductType(int id, string name, decimal baseWorkPrice)
    {
        Id = id;
        Name = name;
        BaseWorkPrice = baseWorkPrice;
    }

    public int Id
    {
        get => _id;
        set
        {
            if (!IsValidId(value))
                throw new ArgumentException("ID типа изделия должен быть положительным числом.", nameof(value));
            _id = value;
        }
    }

    public string Name
    {
        get => _name;
        set
        {
            if (!IsValidName(value))
                throw new ArgumentException("Наименование типа изделия не может быть пустым и не должно превышать 50 символов.", nameof(value));
            _name = value.Trim();
        }
    }

    /// <summary>
    /// Базовая стоимость работы ювелира для данного типа изделия в рублях.
    /// </summary>
    public decimal BaseWorkPrice
    {
        get => _baseWorkPrice;
        set
        {
            if (!IsValidBaseWorkPrice(value))
                throw new ArgumentException("Базовая стоимость работы не может быть отрицательной.", nameof(value));
            _baseWorkPrice = decimal.Round(value, 2);
        }
    }

    // --- Статические методы валидации ---

    public static bool IsValidId(int id) => id > 0;

    public static bool IsValidName(string? name) =>
        !string.IsNullOrWhiteSpace(name) && name.Trim().Length <= 50;

    public static bool IsValidBaseWorkPrice(decimal baseWorkPrice) => baseWorkPrice >= 0;

    // --- Строковое представление и сравнение ---

    public override string ToString() =>
        $"Тип изделия [ID={Id}]: {Name} | Базовая работа: {BaseWorkPrice:F2} руб.";

    public bool Equals(ProductType? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;

        return Id == other.Id &&
               string.Equals(Name, other.Name, StringComparison.OrdinalIgnoreCase) &&
               BaseWorkPrice == other.BaseWorkPrice;
    }

    public override bool Equals(object? obj) => Equals(obj as ProductType);

    public override int GetHashCode() =>
        HashCode.Combine(Id, StringComparer.OrdinalIgnoreCase.GetHashCode(Name), BaseWorkPrice);

    public static bool operator ==(ProductType? left, ProductType? right)
    {
        if (left is null) return right is null;
        return left.Equals(right);
    }

    public static bool operator !=(ProductType? left, ProductType? right) => !(left == right);
}
