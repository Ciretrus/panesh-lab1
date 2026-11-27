using System.Collections.Specialized;
using JewelryWorkshop.Models;
using JewelryWorkshop.Repositories;
using JewelryWorkshop.Views;

namespace JewelryWorkshop.Controllers;

/// <summary>
/// Отдельный контроллер MVC для окна редактирования существующего клиента (ЛР3, пункт 3).
/// Загружает текущие данные клиента, выполняет валидацию изменений, обновляет запись в репозитории
/// и уведомляет главное окно через паттерн Наблюдатель.
/// </summary>
public class EditClientController
{
    private const int DefaultPageSize = 5;

    private readonly Client_rep_base _repository;
    private readonly EditClientWindowView _editView;

    public EditClientController(Client_rep_base repository, EditClientWindowView editView)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(editView);

        _repository = repository;
        _editView = editView;
    }

    /// <summary>
    /// Открытие окна/вкладки редактирования клиента (GET /edit?id=...&returnPage=...).
    /// </summary>
    public string HandleGetForm(NameValueCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);

        int returnPage = 1;
        if (int.TryParse(query["returnPage"], out int parsedPage) && parsedPage >= 1)
        {
            returnPage = parsedPage;
        }

        if (!int.TryParse(query["id"], out int clientId))
        {
            _editView.LoadFromClient(null, returnPage);
            return _editView.RenderHtml();
        }

        Client? existingClient = _repository.GetById(clientId);
        _editView.LoadFromClient(existingClient, returnPage);
        return _editView.RenderHtml();
    }

    /// <summary>
    /// Обработка отправки формы редактирования клиента (POST /edit) с валидацией.
    /// </summary>
    public string HandlePostForm(NameValueCollection formData)
    {
        ArgumentNullException.ThrowIfNull(formData);

        int returnPage = 1;
        if (int.TryParse(formData["returnPage"], out int parsedPage) && parsedPage >= 1)
        {
            returnPage = parsedPage;
        }

        if (!int.TryParse(formData["id"], out int clientId) || clientId <= 0)
        {
            _editView.LoadFromClient(null, returnPage);
            return _editView.RenderHtml();
        }

        string lastName = formData["lastName"]?.Trim() ?? string.Empty;
        string firstName = formData["firstName"]?.Trim() ?? string.Empty;
        string middleName = formData["middleName"]?.Trim() ?? string.Empty;
        string phone = formData["phone"]?.Trim() ?? string.Empty;
        string email = formData["email"]?.Trim() ?? string.Empty;
        string passport = formData["passportSeriesNumber"]?.Trim() ?? string.Empty;
        string address = formData["address"]?.Trim() ?? string.Empty;

        _editView.ClientNotFound = false;
        _editView.ClientId = clientId;
        _editView.ReturnPage = returnPage;
        _editView.LastName = lastName;
        _editView.FirstName = firstName;
        _editView.MiddleName = middleName;
        _editView.Phone = phone;
        _editView.Email = email;
        _editView.PassportSeriesNumber = passport;
        _editView.Address = address;

        try
        {
            var updatedClient = new Client(
                id: clientId,
                lastName: lastName,
                firstName: firstName,
                middleName: string.IsNullOrWhiteSpace(middleName) ? null : middleName,
                phone: phone,
                email: string.IsNullOrWhiteSpace(email) ? null : email,
                passportSeriesNumber: passport,
                address: string.IsNullOrWhiteSpace(address) ? null : address);

            bool replaced = _repository.ReplaceById(clientId, updatedClient);
            if (!replaced)
            {
                _editView.ClientNotFound = true;
                return _editView.RenderHtml();
            }

            _repository.WriteAll();

            // Уведомляем наблюдателей (MainWindowView) об обновлении текущей страницы главного окна
            _repository.NotifyListUpdated(returnPage, DefaultPageSize);

            _editView.ErrorMessage = null;
            _editView.IsSavedSuccessfully = true;
        }
        catch (ArgumentException ex)
        {
            _editView.IsSavedSuccessfully = false;
            _editView.ErrorMessage = $"Ошибка валидации: {ex.Message}";
        }
        catch (Exception ex)
        {
            _editView.IsSavedSuccessfully = false;
            _editView.ErrorMessage = $"Ошибка сохранения в БД (проверьте уникальность телефона и паспорта): {ex.Message}";
        }

        return _editView.RenderHtml();
    }
}
