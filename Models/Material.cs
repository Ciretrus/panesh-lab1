namespace JewelryWorkshop.Models;

/// <summary>
/// Сущность "Материал" ювелирной мастерской (золото, серебро, платина, драгоценные камни и т.д.) (ЛР4).
/// Обеспечивает полную инкапсуляцию и валидацию полей.
/// </summary>
public class Material : IEquatable<Material>
{
    private int _id;
    private string _name = string.Empty;
    private decimal _unitPrice;

    public Material(int id, string name, decimal unitPrice)
    {
        Id = id;
        Name = name;
        UnitPrice = unitPrice;
    }

    public int Id
    {
        get => _id;
        set
        {
            if (!IsValidId(value))
                throw new ArgumentException("ID материала должен быть положительным числом.", nameof(value));
            _id = value;
        }
    }

    public string Name
    {
        get => _name;
        set
        {
            if (!IsValidName(value))
                throw new ArgumentException("Наименование материала не может быть пустым и не должно превышать 100 символов.", nameof(value));
            _name = value.Trim();
        }
    }

    /// <summary>
    /// Стоимость за единицу материала (грамм/карат) в рублях.
    /// </summary>
    public decimal UnitPrice
    {
        get => _unitPrice;
        set
        {
            if (!IsValidUnitPrice(value))
                throw new ArgumentException("Стоимость материала за единицу должна быть строго больше 0.", nameof(value));
            _unitPrice = decimal.Round(value, 2);
        }
    }

    // --- Статические методы валидации ---

    public static bool IsValidId(int id) => id > 0;

    public static bool IsValidName(string? name) =>
        !string.IsNullOrWhiteSpace(name) && name.Trim().Length <= 100;

    public static bool IsValidUnitPrice(decimal unitPrice) => unitPrice > 0;

    // --- Строковое представление и сравнение ---

    public override string ToString() =>
        $"Материал [ID={Id}]: {Name} | Цена за ед.: {UnitPrice:F2} руб.";

    public bool Equals(Material? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;

        return Id == other.Id &&
               string.Equals(Name, other.Name, StringComparison.OrdinalIgnoreCase) &&
               UnitPrice == other.UnitPrice;
    }

    public override bool Equals(object? obj) => Equals(obj as Material);

    public override int GetHashCode() =>
        HashCode.Combine(Id, StringComparer.OrdinalIgnoreCase.GetHashCode(Name), UnitPrice);

    public static bool operator ==(Material? left, Material? right)
    {
        if (left is null) return right is null;
        return left.Equals(right);
    }

    public static bool operator !=(Material? left, Material? right) => !(left == right);
}
