using System.Net;
using System.Text;

namespace JewelryWorkshop.Views;

/// <summary>
/// Единая форма добавления / редактирования типа изделия (View) (ЛР4).
/// </summary>
public class ProductTypeFormView
{
    public string Title { get; set; } = string.Empty;
    public string FormAction { get; set; } = string.Empty;
    public string SubmitButtonText { get; set; } = string.Empty;
    public int? ProductTypeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string BaseWorkPrice { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }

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
        sb.AppendLine("    .card { max-width: 520px; margin: 0 auto; background: #fff; padding: 28px 32px; border-radius: 10px; box-shadow: 0 4px 16px rgba(0,0,0,0.1); }");
        sb.AppendLine("    h1 { margin-top: 0; color: #2c3e50; font-size: 22px; }");
        sb.AppendLine("    .form-group { margin-bottom: 14px; }");
        sb.AppendLine("    label { display: block; font-weight: 600; margin-bottom: 5px; color: #444; font-size: 14px; }");
        sb.AppendLine("    input[type=\"text\"], input[type=\"number\"] { width: 100%; padding: 8px 10px; border: 1px solid #ccd1d9; border-radius: 5px; font-size: 14px; box-sizing: border-box; }");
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

        if (!string.IsNullOrWhiteSpace(ErrorMessage))
        {
            sb.AppendLine($"    <div class=\"error-box\">{WebUtility.HtmlEncode(ErrorMessage)}</div>");
        }

        sb.AppendLine($"    <form method=\"POST\" action=\"{WebUtility.HtmlEncode(FormAction)}\">");
        if (ProductTypeId.HasValue)
        {
            sb.AppendLine($"      <input type=\"hidden\" name=\"id\" value=\"{ProductTypeId.Value}\" />");
        }

        sb.AppendLine("      <div class=\"form-group\">");
        sb.AppendLine("        <label>Наименование типа изделия *</label>");
        sb.AppendLine($"        <input type=\"text\" name=\"name\" value=\"{WebUtility.HtmlEncode(Name)}\" placeholder=\"Например: Кольцо\" required />");
        sb.AppendLine("      </div>");

        sb.AppendLine("      <div class=\"form-group\">");
        sb.AppendLine("        <label>Базовая стоимость работы мастера (руб.) *</label>");
        sb.AppendLine($"        <input type=\"number\" step=\"0.01\" min=\"0\" name=\"baseWorkPrice\" value=\"{WebUtility.HtmlEncode(BaseWorkPrice)}\" placeholder=\"3500.00\" required />");
        sb.AppendLine("      </div>");

        sb.AppendLine("      <div class=\"actions\">");
        sb.AppendLine($"        <button type=\"submit\" class=\"btn btn-primary\">{WebUtility.HtmlEncode(SubmitButtonText)}</button>");
        sb.AppendLine("        <a class=\"btn btn-secondary\" href=\"/product-types\">Назад к списку</a>");
        sb.AppendLine("      </div>");
        sb.AppendLine("    </form>");
        sb.AppendLine("  </div>");
        sb.AppendLine("</body>");
        sb.AppendLine("</html>");
        return sb.ToString();
    }
}
