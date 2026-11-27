using System.Net;
using System.Text;

namespace JewelryWorkshop.Views;

/// <summary>
/// Единый универсальный класс окна/вкладки формы клиента (View) (ЛР3, пункт 4).
/// Не содержит бизнес-логики: логика пустого отображения (добавление) или заполненного (редактирование)
/// полностью определяется контроллерами AddClientController и EditClientController (паттерн Стратегия в MVC).
/// </summary>
public class ClientFormWindowView
{
    public string Title { get; set; } = string.Empty;
    public string FormAction { get; set; } = string.Empty;
    public string SubmitButtonText { get; set; } = string.Empty;
    public string SuccessMessage { get; set; } = string.Empty;

    public int? ClientId { get; set; }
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
        sb.AppendLine("    .card { max-width: 540px; margin: 0 auto; background: #fff; padding: 28px 32px; border-radius: 10px; box-shadow: 0 4px 16px rgba(0,0,0,0.1); }");
        sb.AppendLine("    h1 { margin-top: 0; color: #2c3e50; font-size: 22px; }");
        sb.AppendLine("    .form-group { margin-bottom: 14px; }");
        sb.AppendLine("    label { display: block; font-weight: 600; margin-bottom: 5px; color: #444; font-size: 14px; }");
        sb.AppendLine("    input[type=\"text\"] { width: 100%; padding: 8px 10px; border: 1px solid #ccd1d9; border-radius: 5px; font-size: 14px; box-sizing: border-box; }");
        sb.AppendLine("    .error-box { background: #fdecea; color: #b71c1c; border: 1px solid #f5c6cb; padding: 10px 14px; border-radius: 6px; margin-bottom: 16px; font-size: 14px; }");
        sb.AppendLine("    .success-box { background: #e8f5e9; color: #1b5e20; border: 1px solid #c8e6c9; padding: 14px; border-radius: 6px; margin-bottom: 16px; }");
        sb.AppendLine("    .actions { display: flex; gap: 10px; margin-top: 20px; }");
        sb.AppendLine("    .btn { padding: 9px 16px; border: none; border-radius: 5px; cursor: pointer; text-decoration: none; font-size: 14px; display: inline-block; }");
        sb.AppendLine("    .btn-primary { background: #27ae60; color: #fff; }");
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
            sb.AppendLine($"    <h1>{WebUtility.HtmlEncode(Title)}</h1>");
            sb.AppendLine("    <div class=\"success-box\">");
            sb.AppendLine($"      {WebUtility.HtmlEncode(SuccessMessage)} Обновление главного окна...");
            sb.AppendLine("    </div>");
            sb.AppendLine("    <script>");
            sb.AppendLine("      if (window.opener && !window.opener.closed) {");
            sb.AppendLine($"        window.opener.location.href = '/?page={ReturnPage}';");
            sb.AppendLine("        window.close();");
            sb.AppendLine("      } else {");
            sb.AppendLine($"        window.location.href = '/?page={ReturnPage}';");
            sb.AppendLine("      }");
            sb.AppendLine("    </script>");
            sb.AppendLine($"    <a class=\"btn btn-primary\" href=\"/?page={ReturnPage}\">Вернуться в главное окно</a>");
        }
        else
        {
            sb.AppendLine($"    <h1>{WebUtility.HtmlEncode(Title)}</h1>");

            if (!string.IsNullOrWhiteSpace(ErrorMessage))
            {
                sb.AppendLine($"    <div class=\"error-box\">{WebUtility.HtmlEncode(ErrorMessage)}</div>");
            }

            sb.AppendLine($"    <form method=\"POST\" action=\"{WebUtility.HtmlEncode(FormAction)}\">");
            if (ClientId.HasValue)
            {
                sb.AppendLine($"      <input type=\"hidden\" name=\"id\" value=\"{ClientId.Value}\" />");
            }

            sb.AppendLine($"      <input type=\"hidden\" name=\"returnPage\" value=\"{ReturnPage}\" />");

            sb.AppendLine("      <div class=\"form-group\">");
            sb.AppendLine("        <label>Фамилия *</label>");
            sb.AppendLine($"        <input type=\"text\" name=\"lastName\" value=\"{WebUtility.HtmlEncode(LastName)}\" placeholder=\"Например: Иванов\" required />");
            sb.AppendLine("      </div>");

            sb.AppendLine("      <div class=\"form-group\">");
            sb.AppendLine("        <label>Имя *</label>");
            sb.AppendLine($"        <input type=\"text\" name=\"firstName\" value=\"{WebUtility.HtmlEncode(FirstName)}\" placeholder=\"Например: Иван\" required />");
            sb.AppendLine("      </div>");

            sb.AppendLine("      <div class=\"form-group\">");
            sb.AppendLine("        <label>Отчество (необязательно)</label>");
            sb.AppendLine($"        <input type=\"text\" name=\"middleName\" value=\"{WebUtility.HtmlEncode(MiddleName)}\" placeholder=\"Например: Иванович\" />");
            sb.AppendLine("      </div>");

            sb.AppendLine("      <div class=\"form-group\">");
            sb.AppendLine("        <label>Телефон * (10–15 цифр, опционально '+')</label>");
            sb.AppendLine($"        <input type=\"text\" name=\"phone\" value=\"{WebUtility.HtmlEncode(Phone)}\" placeholder=\"+79991234567\" required />");
            sb.AppendLine("      </div>");

            sb.AppendLine("      <div class=\"form-group\">");
            sb.AppendLine("        <label>Email (необязательно)</label>");
            sb.AppendLine($"        <input type=\"text\" name=\"email\" value=\"{WebUtility.HtmlEncode(Email)}\" placeholder=\"ivanov@mail.ru\" />");
            sb.AppendLine("      </div>");

            sb.AppendLine("      <div class=\"form-group\">");
            sb.AppendLine("        <label>Серия и номер паспорта * (10 цифр, например: 0315 123456)</label>");
            sb.AppendLine($"        <input type=\"text\" name=\"passportSeriesNumber\" value=\"{WebUtility.HtmlEncode(PassportSeriesNumber)}\" placeholder=\"0315 123456\" required />");
            sb.AppendLine("      </div>");

            sb.AppendLine("      <div class=\"form-group\">");
            sb.AppendLine("        <label>Адрес (необязательно)</label>");
            sb.AppendLine($"        <input type=\"text\" name=\"address\" value=\"{WebUtility.HtmlEncode(Address)}\" placeholder=\"г. Краснодар, ул. Красная, 10\" />");
            sb.AppendLine("      </div>");

            sb.AppendLine("      <div class=\"actions\">");
            sb.AppendLine($"        <button type=\"submit\" class=\"btn btn-primary\">{WebUtility.HtmlEncode(SubmitButtonText)}</button>");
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
