using System.Collections.Specialized;
using JewelryWorkshop.Models;
using JewelryWorkshop.Repositories;
using JewelryWorkshop.Views;

namespace JewelryWorkshop.Controllers;

/// <summary>
/// Контроллер MVC для добавления нового клиента (ЛР3, пункт 4).
/// Использует единый класс окна ClientFormWindowView, настраивая его на отображение пустых полей.
/// </summary>
public class AddClientController
{
    private const int DefaultPageSize = 5;

    private readonly Client_rep_base _repository;
    private readonly ClientFormWindowView _formView;

    public AddClientController(Client_rep_base repository, ClientFormWindowView formView)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(formView);

        _repository = repository;
        _formView = formView;
    }

    /// <summary>
    /// Открытие окна добавления клиента с пустыми полями (GET /add).
    /// </summary>
    public string HandleGetForm(NameValueCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);

        int returnPage = 1;
        if (int.TryParse(query["returnPage"], out int parsedPage) && parsedPage >= 1)
        {
            returnPage = parsedPage;
        }

        ConfigureViewForAdd(returnPage);
        _formView.LastName = string.Empty;
        _formView.FirstName = string.Empty;
        _formView.MiddleName = string.Empty;
        _formView.Phone = string.Empty;
        _formView.Email = string.Empty;
        _formView.PassportSeriesNumber = string.Empty;
        _formView.Address = string.Empty;

        return _formView.RenderHtml();
    }

    /// <summary>
    /// Обработка отправки формы добавления клиента (POST /add) с валидацией.
    /// </summary>
    public string HandlePostForm(NameValueCollection formData)
    {
        ArgumentNullException.ThrowIfNull(formData);

        int returnPage = 1;
        if (int.TryParse(formData["returnPage"], out int parsedPage) && parsedPage >= 1)
        {
            returnPage = parsedPage;
        }

        ConfigureViewForAdd(returnPage);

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
            var newClient = new Client(
                id: 1,
                lastName: lastName,
                firstName: firstName,
                middleName: string.IsNullOrWhiteSpace(middleName) ? null : middleName,
                phone: phone,
                email: string.IsNullOrWhiteSpace(email) ? null : email,
                passportSeriesNumber: passport,
                address: string.IsNullOrWhiteSpace(address) ? null : address);

            _repository.Add(newClient);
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

    private void ConfigureViewForAdd(int returnPage)
    {
        _formView.Title = "Добавление нового клиента";
        _formView.FormAction = "/add";
        _formView.SubmitButtonText = "Сохранить клиента";
        _formView.SuccessMessage = "Клиент успешно добавлен!";
        _formView.ClientId = null;
        _formView.ClientNotFound = false;
        _formView.ReturnPage = returnPage;
        _formView.ErrorMessage = null;
        _formView.IsSavedSuccessfully = false;
    }
}
