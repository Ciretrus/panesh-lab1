using System.Net;
using System.Text;
using JewelryWorkshop.Models;

namespace JewelryWorkshop.Views;

/// <summary>
/// Единая форма оформления / редактирования заказа на ювелирное изделие (View) (ЛР4).
/// Не содержит бизнес-логики: отображает справочники клиентов, типов изделий и материалов,
/// переданные контроллером.
/// </summary>
public class OrderFormView
{
    public string Title { get; set; } = string.Empty;
    public string FormAction { get; set; } = string.Empty;
    public string SubmitButtonText { get; set; } = string.Empty;

    public int? OrderId { get; set; }
    public int SelectedClientId { get; set; }
    public int SelectedProductTypeId { get; set; }
    public int SelectedMaterialId { get; set; }
    public string OrderDate { get; set; } = DateOnly.FromDateTime(DateTime.Today).ToString("yyyy-MM-dd");
    public string WeightGrams { get; set; } = string.Empty;
    public string Status { get; set; } = "Принят";
    public string? ErrorMessage { get; set; }

    public IReadOnlyList<Client> Clients { get; set; } = Array.Empty<Client>();
    public IReadOnlyList<ProductType> ProductTypes { get; set; } = Array.Empty<ProductType>();
    public IReadOnlyList<Material> Materials { get; set; } = Array.Empty<Material>();

    public string RenderHtml()
    {
        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang=\"ru\">");
        sb.AppendLine("<head>");
        sb.AppendLine("  <meta charset=\"UTF-8\">");
        sb.AppendLine($"  <title>{WebUtility.HtmlEncode(Title)} — Ювелирная мастерская</title>");
        sb.AppendLine("  <style>");
        sb.AppendLine("    body { font-family: 'Segoe UI', Tahoma, sans-serif; background: #f4f6f9; color: #222; margin: 0; padding: 32px; }");
        sb.AppendLine("    .card { max-width: 560px; margin: 0 auto; background: #fff; padding: 28px 32px; border-radius: 10px; box-shadow: 0 4px 16px rgba(0,0,0,0.1); }");
        sb.AppendLine("    h1 { margin-top: 0; color: #2c3e50; font-size: 22px; }");
        sb.AppendLine("    .form-group { margin-bottom: 14px; }");
        sb.AppendLine("    label { display: block; font-weight: 600; margin-bottom: 5px; color: #444; font-size: 14px; }");
        sb.AppendLine("    input, select { width: 100%; padding: 8px 10px; border: 1px solid #ccd1d9; border-radius: 5px; font-size: 14px; box-sizing: border-box; }");
        sb.AppendLine("    .hint { background: #eef6fc; border: 1px solid #c5e1f5; color: #1f5c87; padding: 10px 12px; border-radius: 6px; font-size: 13px; margin-bottom: 14px; }");
        sb.AppendLine("    .error-box { background: #fdecea; color: #b71c1c; border: 1px solid #f5c6cb; padding: 10px 14px; border-radius: 6px; margin-bottom: 16px; font-size: 14px; }");
        sb.AppendLine("    .actions { display: flex; gap: 10px; margin-top: 20px; }");
        sb.AppendLine("    .btn { padding: 9px 16px; border: none; border-radius: 5px; cursor: pointer; text-decoration: none; font-size: 14px; display: inline-block; }");
        sb.AppendLine("    .btn-primary { background: #27ae60; color: #fff; }");
        sb.AppendLine("    .btn-secondary { background: #7f8c8d; color: #fff; }");
        sb.AppendLine("  </style>");
        sb.AppendLine("</head>");
        sb.AppendLine("<body>");
        sb.AppendLine("  <div class=\"card\">");
        sb.AppendLine($"    <h1>{WebUtility.HtmlEncode(Title)}</h1>");
        sb.AppendLine("    <div class=\"hint\">Итоговая цена рассчитывается автоматически: <strong>Вес (г) &times; Цена материала + Базовая стоимость работы</strong>.</div>");

        if (!string.IsNullOrWhiteSpace(ErrorMessage))
        {
            sb.AppendLine($"    <div class=\"error-box\">{WebUtility.HtmlEncode(ErrorMessage)}</div>");
        }

        sb.AppendLine($"    <form method=\"POST\" action=\"{WebUtility.HtmlEncode(FormAction)}\">");
        if (OrderId.HasValue)
        {
            sb.AppendLine($"      <input type=\"hidden\" name=\"id\" value=\"{OrderId.Value}\" />");
        }

        sb.AppendLine("      <div class=\"form-group\">");
        sb.AppendLine("        <label>Клиент *</label>");
        sb.AppendLine("        <select name=\"clientId\" required>");
        foreach (Client c in Clients)
        {
            string selected = c.Id == SelectedClientId ? " selected" : string.Empty;
            sb.AppendLine($"          <option value=\"{c.Id}\"{selected}>#{c.Id} {WebUtility.HtmlEncode(c.GetShortName())} ({WebUtility.HtmlEncode(c.Phone)})</option>");
        }

        sb.AppendLine("        </select>");
        sb.AppendLine("      </div>");

        sb.AppendLine("      <div class=\"form-group\">");
        sb.AppendLine("        <label>Тип изделия *</label>");
        sb.AppendLine("        <select name=\"productTypeId\" required>");
        foreach (ProductType pt in ProductTypes)
        {
            string selected = pt.Id == SelectedProductTypeId ? " selected" : string.Empty;
            sb.AppendLine($"          <option value=\"{pt.Id}\"{selected}>{WebUtility.HtmlEncode(pt.Name)} (работа: {pt.BaseWorkPrice:F2} руб.)</option>");
        }

        sb.AppendLine("        </select>");
        sb.AppendLine("      </div>");

        sb.AppendLine("      <div class=\"form-group\">");
        sb.AppendLine("        <label>Материал *</label>");
        sb.AppendLine("        <select name=\"materialId\" required>");
        foreach (Material m in Materials)
        {
            string selected = m.Id == SelectedMaterialId ? " selected" : string.Empty;
            sb.AppendLine($"          <option value=\"{m.Id}\"{selected}>{WebUtility.HtmlEncode(m.Name)} ({m.UnitPrice:F2} руб./г)</option>");
        }

        sb.AppendLine("        </select>");
        sb.AppendLine("      </div>");

        sb.AppendLine("      <div class=\"form-group\">");
        sb.AppendLine("        <label>Вес изделия (в граммах) *</label>");
        sb.AppendLine($"        <input type=\"number\" step=\"0.001\" min=\"0.001\" max=\"10000\" name=\"weightGrams\" value=\"{WebUtility.HtmlEncode(WeightGrams)}\" placeholder=\"Например: 4.500\" required />");
        sb.AppendLine("      </div>");

        sb.AppendLine("      <div class=\"form-group\">");
        sb.AppendLine("        <label>Дата оформления *</label>");
        sb.AppendLine($"        <input type=\"date\" name=\"orderDate\" value=\"{WebUtility.HtmlEncode(OrderDate)}\" required />");
        sb.AppendLine("      </div>");

        sb.AppendLine("      <div class=\"form-group\">");
        sb.AppendLine("        <label>Статус заказа *</label>");
        sb.AppendLine("        <select name=\"status\" required>");
        foreach (string allowedStatus in Order.AllowedStatuses)
        {
            string selected = string.Equals(allowedStatus, Status, StringComparison.Ordinal) ? " selected" : string.Empty;
            sb.AppendLine($"          <option value=\"{WebUtility.HtmlEncode(allowedStatus)}\"{selected}>{WebUtility.HtmlEncode(allowedStatus)}</option>");
        }

        sb.AppendLine("        </select>");
        sb.AppendLine("      </div>");

        sb.AppendLine("      <div class=\"actions\">");
        sb.AppendLine($"        <button type=\"submit\" class=\"btn btn-primary\">{WebUtility.HtmlEncode(SubmitButtonText)}</button>");
        sb.AppendLine("        <a class=\"btn btn-secondary\" href=\"/orders\">Назад к заказам</a>");
        sb.AppendLine("      </div>");
        sb.AppendLine("    </form>");
        sb.AppendLine("  </div>");
        sb.AppendLine("</body>");
        sb.AppendLine("</html>");
        return sb.ToString();
    }
}
