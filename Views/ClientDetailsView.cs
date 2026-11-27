using System.Net;
using System.Text;
using JewelryWorkshop.Models;
using JewelryWorkshop.Observer;

namespace JewelryWorkshop.Views;

/// <summary>
/// Класс отдельной вкладки/окна (View) с полной информацией о клиенте (ЛР3, пункт 1).
/// Не содержит бизнес-логики: получает данные от репозитория исключительно через паттерн Наблюдатель.
/// </summary>
public class ClientDetailsView : IRepositoryObserver
{
    private Client? _client;

    public void OnClientsListUpdated(IReadOnlyList<ClientShort> shortClients, int totalCount)
    {
        // Вкладка детального просмотра реагирует только на загрузку деталей конкретного клиента.
    }

    public void OnClientDetailsLoaded(Client? client)
    {
        _client = client;
    }

    public string RenderHtml()
    {
        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang=\"ru\">");
        sb.AppendLine("<head>");
        sb.AppendLine("  <meta charset=\"UTF-8\">");
        sb.AppendLine("  <title>Карточка клиента — Полная информация</title>");
        sb.AppendLine("  <style>");
        sb.AppendLine("    body { font-family: 'Segoe UI', Tahoma, sans-serif; background: #f4f6f9; color: #222; margin: 0; padding: 32px; }");
        sb.AppendLine("    .card { max-width: 560px; margin: 0 auto; background: #fff; padding: 28px 32px; border-radius: 10px; box-shadow: 0 4px 16px rgba(0,0,0,0.1); }");
        sb.AppendLine("    h1 { margin-top: 0; color: #2c3e50; font-size: 22px; }");
        sb.AppendLine("    .row { margin: 10px 0; border-bottom: 1px solid #eee; padding-bottom: 8px; }");
        sb.AppendLine("    .label { font-weight: 600; color: #555; display: inline-block; width: 180px; }");
        sb.AppendLine("    .btn { display: inline-block; margin-top: 16px; padding: 8px 14px; background: #3498db; color: #fff; text-decoration: none; border-radius: 5px; }");
        sb.AppendLine("  </style>");
        sb.AppendLine("</head>");
        sb.AppendLine("<body>");
        sb.AppendLine("  <div class=\"card\">");

        if (_client is null)
        {
            sb.AppendLine("    <h1>Клиент не найден</h1>");
        }
        else
        {
            sb.AppendLine($"    <h1>Полная информация о клиенте #{_client.Id}</h1>");
            sb.AppendLine($"    <div class=\"row\"><span class=\"label\">ID:</span> {_client.Id}</div>");
            sb.AppendLine($"    <div class=\"row\"><span class=\"label\">Фамилия:</span> {WebUtility.HtmlEncode(_client.LastName)}</div>");
            sb.AppendLine($"    <div class=\"row\"><span class=\"label\">Имя:</span> {WebUtility.HtmlEncode(_client.FirstName)}</div>");
            sb.AppendLine($"    <div class=\"row\"><span class=\"label\">Отчество:</span> {WebUtility.HtmlEncode(_client.MiddleName ?? "—")}</div>");
            sb.AppendLine($"    <div class=\"row\"><span class=\"label\">Телефон:</span> {WebUtility.HtmlEncode(_client.Phone)}</div>");
            sb.AppendLine($"    <div class=\"row\"><span class=\"label\">Email:</span> {WebUtility.HtmlEncode(_client.Email ?? "—")}</div>");
            sb.AppendLine($"    <div class=\"row\"><span class=\"label\">Паспорт:</span> {WebUtility.HtmlEncode(_client.PassportSeriesNumber)}</div>");
            sb.AppendLine($"    <div class=\"row\"><span class=\"label\">Адрес:</span> {WebUtility.HtmlEncode(_client.Address ?? "—")}</div>");
        }

        sb.AppendLine("    <a class=\"btn\" href=\"/\">Вернуться к списку</a>");
        sb.AppendLine("  </div>");
        sb.AppendLine("</body>");
        sb.AppendLine("</html>");
        return sb.ToString();
    }
}
