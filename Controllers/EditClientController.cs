using System.Collections.Specialized;
using JewelryWorkshop.Models;
using JewelryWorkshop.Repositories;
using JewelryWorkshop.Views;

namespace JewelryWorkshop.Controllers;

/// <summary>
/// Контроллер MVC для редактирования существующего клиента (ЛР3, пункт 4).
/// Использует единый класс окна ClientFormWindowView, настраивая его на отображение заполненных полей клиента.
/// </summary>
public class EditClientController
{
    private const int DefaultPageSize = 5;

    private readonly Client_rep_base _repository;
    private readonly ClientFormWindowView _formView;

    public EditClientController(Client_rep_base repository, ClientFormWindowView formView)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(formView);

        _repository = repository;
        _formView = formView;
    }

    /// <summary>
    /// Открытие окна редактирования с заполненными полями клиента (GET /edit?id=...&returnPage=...).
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
            ConfigureViewForEdit(0, returnPage);
            _formView.ClientNotFound = true;
            return _formView.RenderHtml();
        }

        ConfigureViewForEdit(clientId, returnPage);
        Client? existingClient = _repository.GetById(clientId);
        if (existingClient is null)
        {
            _formView.ClientNotFound = true;
            return _formView.RenderHtml();
        }

        _formView.LastName = existingClient.LastName;
        _formView.FirstName = existingClient.FirstName;
        _formView.MiddleName = existingClient.MiddleName ?? string.Empty;
        _formView.Phone = existingClient.Phone;
        _formView.Email = existingClient.Email ?? string.Empty;
        _formView.PassportSeriesNumber = existingClient.PassportSeriesNumber;
        _formView.Address = existingClient.Address ?? string.Empty;

        return _formView.RenderHtml();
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
            ConfigureViewForEdit(0, returnPage);
            _formView.ClientNotFound = true;
            return _formView.RenderHtml();
        }

        ConfigureViewForEdit(clientId, returnPage);

        string lastName = formData["lastName"]?.Trim() ?? string.Empty;
        string firstName = formData["firstName"]?.Trim() ?? string.Empty;
        string middleName = formData["middleName"]?.Trim() ?? string.Empty;
        string phone = formData["phone"]?.Trim() ?? string.Empty;
        string email = formData["email"]?.Trim() ?? string.Empty;
        string passport = formData["passportSeriesNumber"]?.Trim() ?? string.Empty;
        string address = formData["address"]?.Trim() ?? string.Empty;

        _formView.LastName = lastName;
        _formView.FirstName = firstName;
        _formView.MiddleName = middleName;
        _formView.Phone = phone;
        _formView.Email = email;
        _formView.PassportSeriesNumber = passport;
        _formView.Address = address;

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
                _formView.ClientNotFound = true;
                return _formView.RenderHtml();
            }

            _repository.WriteAll();

            // Уведомляем наблюдателей (MainWindowView) об обновлении текущей страницы главного окна
            _repository.NotifyListUpdated(returnPage, DefaultPageSize);

            _formView.ErrorMessage = null;
            _formView.IsSavedSuccessfully = true;
        }
        catch (ArgumentException ex)
        {
            _formView.IsSavedSuccessfully = false;
            _formView.ErrorMessage = $"Ошибка валидации: {ex.Message}";
        }
        catch (Exception ex)
        {
            _formView.IsSavedSuccessfully = false;
            _formView.ErrorMessage = $"Ошибка сохранения в БД (проверьте уникальность телефона и паспорта): {ex.Message}";
        }

        return _formView.RenderHtml();
    }

    private void ConfigureViewForEdit(int clientId, int returnPage)
    {
        _formView.Title = $"Редактирование клиента #{clientId}";
        _formView.FormAction = "/edit";
        _formView.SubmitButtonText = "Сохранить изменения";
        _formView.SuccessMessage = "Данные клиента успешно обновлены!";
        _formView.ClientId = clientId;
        _formView.ClientNotFound = false;
        _formView.ReturnPage = returnPage;
        _formView.ErrorMessage = null;
        _formView.IsSavedSuccessfully = false;
    }
}
