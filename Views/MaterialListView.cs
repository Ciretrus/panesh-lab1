using System.Net;
using System.Text;
using JewelryWorkshop.Models;

namespace JewelryWorkshop.Views;

/// <summary>
/// Представление списка материалов (View) (ЛР4).
/// </summary>
public class MaterialListView
{
    public IReadOnlyList<Material> Materials { get; set; } = Array.Empty<Material>();
    public string? StatusMessage { get; set; }
    public string? ErrorMessage { get; set; }

    public string RenderHtml()
    {
        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang=\"ru\">");
        sb.AppendLine("<head>");
        sb.AppendLine("  <meta charset=\"UTF-8\">");
        sb.AppendLine("  <title>Ювелирная мастерская — Материалы</title>");
        sb.AppendLine("  <style>");
        sb.AppendLine("    body { font-family: 'Segoe UI', Tahoma, sans-serif; background: #f4f6f9; color: #222; margin: 0; padding: 24px; }");
        sb.AppendLine("    .container { max-width: 1080px; margin: 0 auto; background: #fff; padding: 24px 32px; border-radius: 10px; box-shadow: 0 4px 16px rgba(0,0,0,0.08); }");
        NavigationHelper.AppendNavigationStyles(sb);
        sb.AppendLine("    .header-bar { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }");
        sb.AppendLine("    h1 { margin: 0; color: #2c3e50; font-size: 24px; }");
        sb.AppendLine("    .status-box { background: #e8f5e9; color: #1b5e20; border: 1px solid #c8e6c9; padding: 10px 14px; border-radius: 6px; margin-bottom: 16px; font-size: 14px; }");
        sb.AppendLine("    .error-box { background: #fdecea; color: #b71c1c; border: 1px solid #f5c6cb; padding: 10px 14px; border-radius: 6px; margin-bottom: 16px; font-size: 14px; }");
        sb.AppendLine("    table { width: 100%; border-collapse: collapse; }");
        sb.AppendLine("    th, td { border: 1px solid #dfe4ea; padding: 10px 14px; text-align: left; }");
        sb.AppendLine("    th { background: #2c3e50; color: #fff; }");
        sb.AppendLine("    tr:nth-child(even) { background: #f8f9fa; }");
        sb.AppendLine("    .btn { display: inline-block; padding: 6px 12px; border-radius: 5px; text-decoration: none; font-size: 13px; margin-right: 6px; border: none; cursor: pointer; }");
        sb.AppendLine("    .btn-success { background: #27ae60; color: #fff; padding: 9px 16px; font-size: 14px; font-weight: 600; }");
        sb.AppendLine("    .btn-warning { background: #e67e22; color: #fff; }");
        sb.AppendLine("    .btn-danger { background: #e74c3c; color: #fff; }");
        sb.AppendLine("  </style>");
        sb.AppendLine("</head>");
        sb.AppendLine("<body>");
        sb.AppendLine("  <div class=\"container\">");
        NavigationHelper.AppendNavigationBar(sb, "materials");
        sb.AppendLine("    <div class=\"header-bar\">");
        sb.AppendLine($"      <h1>Справочник материалов ({Materials.Count})</h1>");
        sb.AppendLine("      <a class=\"btn btn-success\" href=\"/materials/add\">+ Добавить материал</a>");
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
        sb.AppendLine("          <th>Наименование материала</th>");
        sb.AppendLine("          <th>Стоимость за ед. (руб./г)</th>");
        sb.AppendLine("          <th>Действия</th>");
        sb.AppendLine("        </tr>");
        sb.AppendLine("      </thead>");
        sb.AppendLine("      <tbody>");

        if (Materials.Count == 0)
        {
            sb.AppendLine("        <tr><td colspan=\"4\">Список материалов пуст.</td></tr>");
        }
        else
        {
            foreach (Material material in Materials)
            {
                sb.AppendLine("        <tr>");
                sb.AppendLine($"          <td>{material.Id}</td>");
                sb.AppendLine($"          <td>{WebUtility.HtmlEncode(material.Name)}</td>");
                sb.AppendLine($"          <td>{material.UnitPrice:F2} руб.</td>");
                sb.AppendLine("          <td>");
                sb.AppendLine($"            <a class=\"btn btn-warning\" href=\"/materials/edit?id={material.Id}\">Редактировать</a>");
                sb.AppendLine($"            <form method=\"POST\" action=\"/materials/delete\" style=\"display:inline;\" onsubmit=\"return confirm('Удалить материал #{material.Id}?');\">");
                sb.AppendLine($"              <input type=\"hidden\" name=\"id\" value=\"{material.Id}\" />");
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
}
