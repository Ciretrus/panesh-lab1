using System.Net;
using System.Text;
using JewelryWorkshop.Models;

namespace JewelryWorkshop.Views;

/// <summary>
/// Класс окна/вкладки редактирования существующего клиента (View) (ЛР3, пункт 3).
/// Не содержит бизнес-логики: только отрисовывает предзаполненную HTML-форму, сообщения об ошибках валидации
/// и скрипт закрытия вкладки с обновлением текущей страницы главного окна.
/// </summary>
public class EditClientWindowView
{
    public int ClientId { get; set; }
    public int ReturnPage { get; set; } = 1;
    public bool ClientNotFound { get; set; }
    public string? ErrorMessage { get; set; }
    public bool IsSavedSuccessfully { get; set; }

    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PassportSeriesNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public void LoadFromClient(Client? client, int returnPage)
    {
        ReturnPage = returnPage;
        ErrorMessage = null;
        IsSavedSuccessfully = false;

        if (client is null)
        {
            ClientNotFound = true;
            return;
        }

        ClientNotFound = false;
        ClientId = client.Id;
        LastName = client.LastName;
        FirstName = client.FirstName;
        MiddleName = client.MiddleName ?? string.Empty;
        Phone = client.Phone;
        Email = client.Email ?? string.Empty;
        PassportSeriesNumber = client.PassportSeriesNumber;
        Address = client.Address ?? string.Empty;
    }

    public string RenderHtml()
    {
        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang=\"ru\">");
        sb.AppendLine("<head>");
        sb.AppendLine("  <meta charset=\"UTF-8\">");
        sb.AppendLine($"  <title>Редактирование клиента #{ClientId} — Ювелирная мастерская</title>");
        sb.AppendLine("  <style>");
        sb.AppendLine("    body { font-family: 'Segoe UI', Tahoma, sans-serif; background: #f4f6f9; color: #222; margin: 0; padding: 32px; }");
        sb.AppendLine("    .card { max-width: 540px; margin: 0 auto; background: #fff; padding: 28px 32px; border-radius: 10px; box-shadow: 0 4px 16px rgba(0,0,0,0.1); }");
        sb.AppendLine("    h1 { margin-top: 0; color: #2c3e50; font-size: 22px; }");
        sb.AppendLine("    .form-group { margin-bottom: 14px; }");
        sb.AppendLine("    label { display: block; font-weight: 600; margin-bottom: 5px; color: #444; font-size: 14px; }");
        sb.AppendLine("    input[type=\"text\"] { width: 100%; padding: 8px 10px; border: 1px solid #ccd1d9; border-radius: 5px; font-size: 14px; box-sizing: border-box; }");
        sb.AppendLine("    .error-box { background: #fdecea; color: #b71c1c; border: 1px solid #f5c6cb; padding: 10px 14px; border-radius: 6px; margin-bottom: 16px; font-size: 14px; }");
        sb.AppendLine("    .success-box { background: #e8f5e9; color: #1b5e20; border: 1px solid #c8e6c9; padding: 14px; border-radius: 6px; margin-bottom: 16px; }");
        sb.AppendLine("    .actions { display: flex; gap: 10px; margin-top: 20px; }");
        sb.AppendLine("    .btn { padding: 9px 16px; border: none; border-radius: 5px; cursor: pointer; text-decoration: none; font-size: 14px; display: inline-block; }");
        sb.AppendLine("    .btn-warning { background: #e67e22; color: #fff; }");
        sb.AppendLine("    .btn-secondary { background: #7f8c8d; color: #fff; }");
        sb.AppendLine("  </style>");
        sb.AppendLine("</head>");
        sb.AppendLine("<body>");
        sb.AppendLine("  <div class=\"card\">");

        if (ClientNotFound)
        {
            sb.AppendLine("    <h1>Клиент не найден</h1>");
            sb.AppendLine($"    <a class=\"btn btn-secondary\" href=\"/?page={ReturnPage}\">Вернуться в главное окно</a>");
        }
        else if (IsSavedSuccessfully)
        {
            sb.AppendLine($"    <h1>Редактирование клиента #{ClientId}</h1>");
            sb.AppendLine("    <div class=\"success-box\">");
            sb.AppendLine("      Данные клиента успешно обновлены! Обновление главного окна...");
            sb.AppendLine("    </div>");
            sb.AppendLine("    <script>");
            sb.AppendLine("      if (window.opener && !window.opener.closed) {");
            sb.AppendLine($"        window.opener.location.href = '/?page={ReturnPage}';");
            sb.AppendLine("        window.close();");
            sb.AppendLine("      } else {");
            sb.AppendLine($"        window.location.href = '/?page={ReturnPage}';");
            sb.AppendLine("      }");
            sb.AppendLine("    </script>");
            sb.AppendLine($"    <a class=\"btn btn-warning\" href=\"/?page={ReturnPage}\">Вернуться в главное окно</a>");
        }
        else
        {
            sb.AppendLine($"    <h1>Редактирование клиента #{ClientId}</h1>");

            if (!string.IsNullOrWhiteSpace(ErrorMessage))
            {
                sb.AppendLine($"    <div class=\"error-box\">{WebUtility.HtmlEncode(ErrorMessage)}</div>");
            }

            sb.AppendLine("    <form method=\"POST\" action=\"/edit\">");
            sb.AppendLine($"      <input type=\"hidden\" name=\"id\" value=\"{ClientId}\" />");
            sb.AppendLine($"      <input type=\"hidden\" name=\"returnPage\" value=\"{ReturnPage}\" />");

            sb.AppendLine("      <div class=\"form-group\">");
            sb.AppendLine("        <label>Фамилия *</label>");
            sb.AppendLine($"        <input type=\"text\" name=\"lastName\" value=\"{WebUtility.HtmlEncode(LastName)}\" required />");
            sb.AppendLine("      </div>");

            sb.AppendLine("      <div class=\"form-group\">");
            sb.AppendLine("        <label>Имя *</label>");
            sb.AppendLine($"        <input type=\"text\" name=\"firstName\" value=\"{WebUtility.HtmlEncode(FirstName)}\" required />");
            sb.AppendLine("      </div>");

            sb.AppendLine("      <div class=\"form-group\">");
            sb.AppendLine("        <label>Отчество (необязательно)</label>");
            sb.AppendLine($"        <input type=\"text\" name=\"middleName\" value=\"{WebUtility.HtmlEncode(MiddleName)}\" />");
            sb.AppendLine("      </div>");

            sb.AppendLine("      <div class=\"form-group\">");
            sb.AppendLine("        <label>Телефон * (10–15 цифр, опционально '+')</label>");
            sb.AppendLine($"        <input type=\"text\" name=\"phone\" value=\"{WebUtility.HtmlEncode(Phone)}\" required />");
            sb.AppendLine("      </div>");

            sb.AppendLine("      <div class=\"form-group\">");
            sb.AppendLine("        <label>Email (необязательно)</label>");
            sb.AppendLine($"        <input type=\"text\" name=\"email\" value=\"{WebUtility.HtmlEncode(Email)}\" />");
            sb.AppendLine("      </div>");

            sb.AppendLine("      <div class=\"form-group\">");
            sb.AppendLine("        <label>Серия и номер паспорта * (10 цифр)</label>");
            sb.AppendLine($"        <input type=\"text\" name=\"passportSeriesNumber\" value=\"{WebUtility.HtmlEncode(PassportSeriesNumber)}\" required />");
            sb.AppendLine("      </div>");

            sb.AppendLine("      <div class=\"form-group\">");
            sb.AppendLine("        <label>Адрес (необязательно)</label>");
            sb.AppendLine($"        <input type=\"text\" name=\"address\" value=\"{WebUtility.HtmlEncode(Address)}\" />");
            sb.AppendLine("      </div>");

            sb.AppendLine("      <div class=\"actions\">");
            sb.AppendLine("        <button type=\"submit\" class=\"btn btn-warning\">Сохранить изменения</button>");
            sb.AppendLine($"        <a class=\"btn btn-secondary\" href=\"/?page={ReturnPage}\" onclick=\"if(window.opener && !window.opener.closed){{ window.opener.location.href='/?page={ReturnPage}'; window.close(); return false; }}\">Отмена / Закрыть</a>");
            sb.AppendLine("      </div>");
            sb.AppendLine("    </form>");
        }

        sb.AppendLine("  </div>");
        sb.AppendLine("</body>");
        sb.AppendLine("</html>");
        return sb.ToString();
    }
}
