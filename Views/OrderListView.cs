using System.Net;
using System.Text;
using JewelryWorkshop.Models;

namespace JewelryWorkshop.Views;

/// <summary>
/// Представление списка заказов на изготовление ювелирных изделий (View) (ЛР4).
/// </summary>
public class OrderListView
{
    public IReadOnlyList<Order> Orders { get; set; } = Array.Empty<Order>();
    public string CurrentSort { get; set; } = "id";
    public decimal TotalRevenue { get; set; }
    public string? StatusMessage { get; set; }
    public string? ErrorMessage { get; set; }

    public string RenderHtml()
    {
        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang=\"ru\">");
        sb.AppendLine("<head>");
        sb.AppendLine("  <meta charset=\"UTF-8\">");
        sb.AppendLine("  <title>Ювелирная мастерская — Заказы</title>");
        sb.AppendLine("  <style>");
        sb.AppendLine("    body { font-family: 'Segoe UI', Tahoma, sans-serif; background: #f4f6f9; color: #222; margin: 0; padding: 24px; }");
        sb.AppendLine("    .container { max-width: 1180px; margin: 0 auto; background: #fff; padding: 24px 32px; border-radius: 10px; box-shadow: 0 4px 16px rgba(0,0,0,0.08); }");
        NavigationHelper.AppendNavigationStyles(sb);
        sb.AppendLine("    .header-bar { display: flex; justify-content: space-between; align-items: center; margin-bottom: 12px; }");
        sb.AppendLine("    .toolbar { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; background: #f8f9fa; padding: 10px 14px; border-radius: 6px; border: 1px solid #e2e6ea; flex-wrap: wrap; gap: 8px; }");
        sb.AppendLine("    h1 { margin: 0; color: #2c3e50; font-size: 24px; }");
        sb.AppendLine("    .status-box { background: #e8f5e9; color: #1b5e20; border: 1px solid #c8e6c9; padding: 10px 14px; border-radius: 6px; margin-bottom: 16px; font-size: 14px; }");
        sb.AppendLine("    .error-box { background: #fdecea; color: #b71c1c; border: 1px solid #f5c6cb; padding: 10px 14px; border-radius: 6px; margin-bottom: 16px; font-size: 14px; }");
        sb.AppendLine("    table { width: 100%; border-collapse: collapse; }");
        sb.AppendLine("    th, td { border: 1px solid #dfe4ea; padding: 10px 12px; text-align: left; font-size: 14px; }");
        sb.AppendLine("    th { background: #2c3e50; color: #fff; }");
        sb.AppendLine("    tr:nth-child(even) { background: #f8f9fa; }");
        sb.AppendLine("    .badge { display: inline-block; padding: 3px 8px; border-radius: 12px; font-size: 12px; font-weight: 600; background: #dfe6e9; color: #2d3436; }");
        sb.AppendLine("    .btn { display: inline-block; padding: 6px 12px; border-radius: 5px; text-decoration: none; font-size: 13px; margin-right: 4px; border: none; cursor: pointer; }");
        sb.AppendLine("    .btn-primary { background: #3498db; color: #fff; }");
        sb.AppendLine("    .btn-success { background: #27ae60; color: #fff; padding: 9px 16px; font-size: 14px; font-weight: 600; }");
        sb.AppendLine("    .btn-warning { background: #e67e22; color: #fff; }");
        sb.AppendLine("    .btn-danger { background: #e74c3c; color: #fff; }");
        sb.AppendLine("    .btn-secondary { background: #7f8c8d; color: #fff; }");
        sb.AppendLine("  </style>");
        sb.AppendLine("</head>");
        sb.AppendLine("<body>");
        sb.AppendLine("  <div class=\"container\">");
        NavigationHelper.AppendNavigationBar(sb, "orders");
        sb.AppendLine("    <div class=\"header-bar\">");
        sb.AppendLine("      <h1>Заказы ювелирной мастерской</h1>");
        sb.AppendLine("      <a class=\"btn btn-success\" href=\"/orders/add\">+ Оформить заказ</a>");
        sb.AppendLine("    </div>");

        sb.AppendLine("    <div class=\"toolbar\">");
        sb.AppendLine($"      <div>Всего заказов: <strong>{Orders.Count}</strong> | Общая сумма: <strong>{TotalRevenue:F2} руб.</strong></div>");
        sb.AppendLine("      <div>");
        sb.AppendLine($"        <a class=\"btn {GetSortBtnClass("id")}\" href=\"/orders?sort=id\">По ID</a>");
        sb.AppendLine($"        <a class=\"btn {GetSortBtnClass("date")}\" href=\"/orders?sort=date\">По дате</a>");
        sb.AppendLine($"        <a class=\"btn {GetSortBtnClass("price")}\" href=\"/orders?sort=price\">По цене</a>");
        sb.AppendLine($"        <a class=\"btn {GetSortBtnClass("status")}\" href=\"/orders?sort=status\">По статусу</a>");
        sb.AppendLine("      </div>");
        sb.AppendLine("    </div>");

        if (!string.IsNullOrWhiteSpace(StatusMessage))
        {
            sb.AppendLine($"    <div class=\"status-box\">{WebUtility.HtmlEncode(StatusMessage)}</div>");
        }

        if (!string.IsNullOrWhiteSpace(ErrorMessage))
        {
            sb.AppendLine($"    <div class=\"error-box\">{WebUtility.HtmlEncode(ErrorMessage)}</div>");
        }

        sb.AppendLine("    <table>");
        sb.AppendLine("      <thead>");
        sb.AppendLine("        <tr>");
        sb.AppendLine("          <th>ID</th>");
        sb.AppendLine("          <th>Дата</th>");
        sb.AppendLine("          <th>Клиент</th>");
        sb.AppendLine("          <th>Тип изделия</th>");
        sb.AppendLine("          <th>Материал</th>");
        sb.AppendLine("          <th>Вес (г)</th>");
        sb.AppendLine("          <th>Итоговая цена</th>");
        sb.AppendLine("          <th>Статус</th>");
        sb.AppendLine("          <th>Действия</th>");
        sb.AppendLine("        </tr>");
        sb.AppendLine("      </thead>");
        sb.AppendLine("      <tbody>");

        if (Orders.Count == 0)
        {
            sb.AppendLine("        <tr><td colspan=\"9\">Заказов пока нет.</td></tr>");
        }
        else
        {
            foreach (Order order in Orders)
            {
                string clientDisplay = order.Client is not null ? $"{order.Client.ShortName} ({order.Client.Phone})" : $"ID #{order.ClientId}";
                string productTypeDisplay = order.ProductType?.Name ?? $"ID #{order.ProductTypeId}";
                string materialDisplay = order.Material?.Name ?? $"ID #{order.MaterialId}";

                sb.AppendLine("        <tr>");
                sb.AppendLine($"          <td>{order.Id}</td>");
                sb.AppendLine($"          <td>{order.OrderDate:yyyy-MM-dd}</td>");
                sb.AppendLine($"          <td>{WebUtility.HtmlEncode(clientDisplay)}</td>");
                sb.AppendLine($"          <td>{WebUtility.HtmlEncode(productTypeDisplay)}</td>");
                sb.AppendLine($"          <td>{WebUtility.HtmlEncode(materialDisplay)}</td>");
                sb.AppendLine($"          <td>{order.WeightGrams:F3} г</td>");
                sb.AppendLine($"          <td><strong>{order.TotalPrice:F2} руб.</strong></td>");
                sb.AppendLine($"          <td><span class=\"badge\">{WebUtility.HtmlEncode(order.Status)}</span></td>");
                sb.AppendLine("          <td>");
                sb.AppendLine($"            <a class=\"btn btn-warning\" href=\"/orders/edit?id={order.Id}\">Редактировать</a>");
                sb.AppendLine($"            <form method=\"POST\" action=\"/orders/delete\" style=\"display:inline;\" onsubmit=\"return confirm('Удалить заказ #{order.Id}?');\">");
                sb.AppendLine($"              <input type=\"hidden\" name=\"id\" value=\"{order.Id}\" />");
                sb.AppendLine("              <button type=\"submit\" class=\"btn btn-danger\">Удалить</button>");
                sb.AppendLine("            </form>");
                sb.AppendLine("          </td>");
                sb.AppendLine("        </tr>");
            }
        }

        sb.AppendLine("      </tbody>");
        sb.AppendLine("    </table>");
        sb.AppendLine("  </div>");
        sb.AppendLine("</body>");
        sb.AppendLine("</html>");
        return sb.ToString();
    }

    private string GetSortBtnClass(string sort) =>
        string.Equals(CurrentSort, sort, StringComparison.OrdinalIgnoreCase) ? "btn-primary" : "btn-secondary";
}
