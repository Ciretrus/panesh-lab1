using System.Text;

namespace JewelryWorkshop.Views;

/// <summary>
/// Общая панель навигации по разделам предметной области "Ювелирная мастерская" (ЛР4).
/// </summary>
public static class NavigationHelper
{
    public static void AppendNavigationStyles(StringBuilder sb)
    {
        ArgumentNullException.ThrowIfNull(sb);
        sb.AppendLine("    .nav { display: flex; gap: 10px; margin-bottom: 20px; padding-bottom: 14px; border-bottom: 2px solid #ecf0f1; flex-wrap: wrap; }");
        sb.AppendLine("    .nav a { padding: 8px 16px; border-radius: 6px; text-decoration: none; font-weight: 600; font-size: 14px; color: #2c3e50; background: #ecf0f1; }");
        sb.AppendLine("    .nav a.active { background: #2c3e50; color: #fff; }");
        sb.AppendLine("    .nav a:hover:not(.active) { background: #dfe6e9; }");
    }

    public static void AppendNavigationBar(StringBuilder sb, string activeSection)
    {
        ArgumentNullException.ThrowIfNull(sb);
        sb.AppendLine("    <nav class=\"nav\">");
        sb.AppendLine($"      <a href=\"/\" class=\"{GetActiveClass(activeSection, "clients")}\">Клиенты</a>");
        sb.AppendLine($"      <a href=\"/materials\" class=\"{GetActiveClass(activeSection, "materials")}\">Материалы</a>");
        sb.AppendLine($"      <a href=\"/product-types\" class=\"{GetActiveClass(activeSection, "product-types")}\">Типы изделий</a>");
        sb.AppendLine($"      <a href=\"/orders\" class=\"{GetActiveClass(activeSection, "orders")}\">Заказы</a>");
        sb.AppendLine("    </nav>");
    }

    private static string GetActiveClass(string current, string target) =>
        string.Equals(current, target, StringComparison.OrdinalIgnoreCase) ? "active" : string.Empty;
}
