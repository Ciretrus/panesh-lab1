using System.Net;
using System.Text;
using JewelryWorkshop.Models;
using JewelryWorkshop.Observer;

namespace JewelryWorkshop.Views;

/// <summary>
/// Класс главного окна (View) веб-приложения (ЛР3, пункты 1-7).
/// Не содержит бизнес-логики: отображает таблицу с краткой информацией (ClientShort),
/// панель сортировки, кнопки открытия окон просмотра, добавления, редактирования, удаления и модальное окно.
/// </summary>
public class MainWindowView : IRepositoryObserver
{
    private IReadOnlyList<ClientShort> _shortClients = Array.Empty<ClientShort>();
    private int _totalCount;
    private Client? _selectedClient;
    private bool _showDetailsModal;

    public int CurrentPage { get; set; } = 1;
    public int PageSize { get; set; } = 5;
    public int TotalPages { get; set; } = 1;
    public string CurrentSort { get; set; } = "id";
    public string? StatusMessage { get; set; }
    public string? ErrorMessage { get; set; }

    // --- Реализация интерфейса IRepositoryObserver ---

    public void OnClientsListUpdated(IReadOnlyList<ClientShort> shortClients, int totalCount)
    {
        _shortClients = shortClients;
        _totalCount = totalCount;
    }

    public void OnClientDetailsLoaded(Client? client)
    {
        _selectedClient = client;
        _showDetailsModal = true;
    }

    public void ClearDetailsModal()
    {
        _selectedClient = null;
        _showDetailsModal = false;
    }

    /// <summary>
    /// Отрисовка HTML-страницы главного окна.
    /// </summary>
    public string RenderHtml()
    {
        string sortLabel = string.Equals(CurrentSort, "field", StringComparison.OrdinalIgnoreCase)
            ? "По фамилии (А–Я)"
            : "По ID (по умолчанию)";

        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang=\"ru\">");
        sb.AppendLine("<head>");
        sb.AppendLine("  <meta charset=\"UTF-8\">");
        sb.AppendLine("  <title>Ювелирная мастерская — Список клиентов</title>");
        sb.AppendLine("  <style>");
        sb.AppendLine("    body { font-family: 'Segoe UI', Tahoma, sans-serif; background: #f4f6f9; color: #222; margin: 0; padding: 24px; }");
        sb.AppendLine("    .container { max-width: 1080px; margin: 0 auto; background: #fff; padding: 24px 32px; border-radius: 10px; box-shadow: 0 4px 16px rgba(0,0,0,0.08); }");
        NavigationHelper.AppendNavigationStyles(sb);
        sb.AppendLine("    .header-bar { display: flex; justify-content: space-between; align-items: center; margin-bottom: 12px; }");
        sb.AppendLine("    .toolbar { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; background: #f8f9fa; padding: 10px 14px; border-radius: 6px; border: 1px solid #e2e6ea; }");
        sb.AppendLine("    h1 { margin: 0; color: #2c3e50; font-size: 24px; }");
        sb.AppendLine("    .meta { color: #555; }");
        sb.AppendLine("    .status-box { background: #e8f5e9; color: #1b5e20; border: 1px solid #c8e6c9; padding: 10px 14px; border-radius: 6px; margin-bottom: 16px; font-size: 14px; }");
        sb.AppendLine("    .error-box { background: #fdecea; color: #b71c1c; border: 1px solid #f5c6cb; padding: 10px 14px; border-radius: 6px; margin-bottom: 16px; font-size: 14px; }");
        sb.AppendLine("    table { width: 100%; border-collapse: collapse; margin-bottom: 20px; }");
        sb.AppendLine("    th, td { border: 1px solid #dfe4ea; padding: 10px 14px; text-align: left; }");
        sb.AppendLine("    th { background: #2c3e50; color: #fff; }");
        sb.AppendLine("    tr:nth-child(even) { background: #f8f9fa; }");
        sb.AppendLine("    tr:hover { background: #eef3f8; }");
        sb.AppendLine("    .btn { display: inline-block; padding: 6px 12px; border-radius: 5px; text-decoration: none; font-size: 13px; margin-right: 6px; border: none; cursor: pointer; }");
        sb.AppendLine("    .btn-primary { background: #3498db; color: #fff; }");
        sb.AppendLine("    .btn-success { background: #27ae60; color: #fff; padding: 9px 16px; font-size: 14px; font-weight: 600; }");
        sb.AppendLine("    .btn-warning { background: #e67e22; color: #fff; }");
        sb.AppendLine("    .btn-danger { background: #e74c3c; color: #fff; }");
        sb.AppendLine("    .btn-secondary { background: #7f8c8d; color: #fff; }");
        sb.AppendLine("    .pagination { display: flex; gap: 8px; align-items: center; margin-top: 12px; }");
        sb.AppendLine("    .modal-backdrop { position: fixed; inset: 0; background: rgba(0,0,0,0.5); display: flex; align-items: center; justify-content: center; }");
        sb.AppendLine("    .modal { background: #fff; padding: 24px 30px; border-radius: 10px; max-width: 520px; width: 100%; box-shadow: 0 10px 30px rgba(0,0,0,0.25); }");
        sb.AppendLine("    .modal h2 { margin-top: 0; color: #2c3e50; }");
        sb.AppendLine("    .detail-row { margin: 8px 0; border-bottom: 1px solid #eee; padding-bottom: 6px; }");
        sb.AppendLine("    .detail-label { font-weight: 600; color: #555; display: inline-block; width: 170px; }");
        sb.AppendLine("  </style>");
        sb.AppendLine("</head>");
        sb.AppendLine("<body>");
        sb.AppendLine("  <div class=\"container\">");
        NavigationHelper.AppendNavigationBar(sb, "clients");
        sb.AppendLine("    <div class=\"header-bar\">");
        sb.AppendLine("      <h1>Ювелирная мастерская — Клиенты (Краткая информация)</h1>");
        sb.AppendLine($"      <a class=\"btn btn-success\" href=\"/add?returnPage={CurrentPage}\" target=\"_blank\">+ Добавить клиента</a>");
        sb.AppendLine("    </div>");

        sb.AppendLine("    <div class=\"toolbar\">");
        sb.AppendLine($"      <div class=\"meta\">Всего клиентов: <strong>{_totalCount}</strong> | Страница {CurrentPage} из {TotalPages} | Сортировка: <strong>{sortLabel}</strong></div>");
        sb.AppendLine("      <div>");
        string sortFieldBtnClass = string.Equals(CurrentSort, "field", StringComparison.OrdinalIgnoreCase) ? "btn-primary" : "btn-secondary";
        string sortIdBtnClass = string.Equals(CurrentSort, "id", StringComparison.OrdinalIgnoreCase) ? "btn-primary" : "btn-secondary";
        sb.AppendLine($"        <a class=\"btn {sortFieldBtnClass}\" href=\"/?page=1&sort=field\">Сортировать по фамилии (А–Я)</a>");
        sb.AppendLine($"        <a class=\"btn {sortIdBtnClass}\" href=\"/?page=1&sort=id\">По ID</a>");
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
        sb.AppendLine("          <th>Фамилия И. О.</th>");
        sb.AppendLine("          <th>Телефон</th>");
        sb.AppendLine("          <th>Серия и номер паспорта</th>");
        sb.AppendLine("          <th>Действия</th>");
        sb.AppendLine("        </tr>");
        sb.AppendLine("      </thead>");
        sb.AppendLine("      <tbody>");

        if (_shortClients.Count == 0)
        {
            sb.AppendLine("        <tr><td colspan=\"5\">Список клиентов пуст.</td></tr>");
        }
        else
        {
            foreach (ClientShort client in _shortClients)
            {
                sb.AppendLine("        <tr>");
                sb.AppendLine($"          <td>{client.Id}</td>");
                sb.AppendLine($"          <td>{WebUtility.HtmlEncode(client.ShortName)}</td>");
                sb.AppendLine($"          <td>{WebUtility.HtmlEncode(client.Phone)}</td>");
                sb.AppendLine($"          <td>{WebUtility.HtmlEncode(client.PassportSeriesNumber)}</td>");
                sb.AppendLine("          <td>");
                sb.AppendLine($"            <a class=\"btn btn-primary\" href=\"/?page={CurrentPage}&detailsId={client.Id}\">Окно поверх</a>");
                sb.AppendLine($"            <a class=\"btn btn-secondary\" href=\"/details?id={client.Id}\" target=\"_blank\">В новой вкладке</a>");
                sb.AppendLine($"            <a class=\"btn btn-warning\" href=\"/edit?id={client.Id}&returnPage={CurrentPage}\" target=\"_blank\">Редактировать</a>");
                sb.AppendLine($"            <form method=\"POST\" action=\"/delete\" style=\"display:inline;\" onsubmit=\"return confirm('Удалить клиента #{client.Id}?');\">");
                sb.AppendLine($"              <input type=\"hidden\" name=\"id\" value=\"{client.Id}\" />");
                sb.AppendLine($"              <input type=\"hidden\" name=\"returnPage\" value=\"{CurrentPage}\" />");
                sb.AppendLine("              <button type=\"submit\" class=\"btn btn-danger\">Удалить</button>");
                sb.AppendLine("            </form>");
                sb.AppendLine("          </td>");
                sb.AppendLine("        </tr>");
            }
        }

        sb.AppendLine("      </tbody>");
        sb.AppendLine("    </table>");

        sb.AppendLine("    <div class=\"pagination\">");
        if (CurrentPage > 1)
        {
            sb.AppendLine($"      <a class=\"btn btn-secondary\" href=\"/?page={CurrentPage - 1}\">&laquo; Назад</a>");
        }

        for (int p = 1; p <= TotalPages; p++)
        {
            string activeClass = p == CurrentPage ? "btn-primary" : "btn-secondary";
            sb.AppendLine($"      <a class=\"btn {activeClass}\" href=\"/?page={p}\">{p}</a>");
        }

        if (CurrentPage < TotalPages)
        {
            sb.AppendLine($"      <a class=\"btn btn-secondary\" href=\"/?page={CurrentPage + 1}\">Вперёд &raquo;</a>");
        }

        sb.AppendLine("    </div>");
        sb.AppendLine("  </div>");

        if (_showDetailsModal)
        {
            RenderDetailsModal(sb);
        }

        sb.AppendLine("</body>");
        sb.AppendLine("</html>");
        return sb.ToString();
    }

    private void RenderDetailsModal(StringBuilder sb)
    {
        sb.AppendLine("  <div class=\"modal-backdrop\">");
        sb.AppendLine("    <div class=\"modal\">");
        if (_selectedClient is null)
        {
            sb.AppendLine("      <h2>Клиент не найден</h2>");
        }
        else
        {
            sb.AppendLine($"      <h2>Полная информация о клиенте #{_selectedClient.Id}</h2>");
            sb.AppendLine($"      <div class=\"detail-row\"><span class=\"detail-label\">ID:</span> {_selectedClient.Id}</div>");
            sb.AppendLine($"      <div class=\"detail-row\"><span class=\"detail-label\">Фамилия:</span> {WebUtility.HtmlEncode(_selectedClient.LastName)}</div>");
            sb.AppendLine($"      <div class=\"detail-row\"><span class=\"detail-label\">Имя:</span> {WebUtility.HtmlEncode(_selectedClient.FirstName)}</div>");
            sb.AppendLine($"      <div class=\"detail-row\"><span class=\"detail-label\">Отчество:</span> {WebUtility.HtmlEncode(_selectedClient.MiddleName ?? "—")}</div>");
            sb.AppendLine($"      <div class=\"detail-row\"><span class=\"detail-label\">Телефон:</span> {WebUtility.HtmlEncode(_selectedClient.Phone)}</div>");
            sb.AppendLine($"      <div class=\"detail-row\"><span class=\"detail-label\">Email:</span> {WebUtility.HtmlEncode(_selectedClient.Email ?? "—")}</div>");
            sb.AppendLine($"      <div class=\"detail-row\"><span class=\"detail-label\">Паспорт:</span> {WebUtility.HtmlEncode(_selectedClient.PassportSeriesNumber)}</div>");
            sb.AppendLine($"      <div class=\"detail-row\"><span class=\"detail-label\">Адрес:</span> {WebUtility.HtmlEncode(_selectedClient.Address ?? "—")}</div>");
        }

        sb.AppendLine($"      <div style=\"margin-top: 18px; text-align: right;\"><a class=\"btn btn-primary\" href=\"/?page={CurrentPage}\">Закрыть окно</a></div>");
        sb.AppendLine("    </div>");
        sb.AppendLine("  </div>");
    }
}
