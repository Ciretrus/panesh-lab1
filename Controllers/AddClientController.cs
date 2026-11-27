using System.Collections.Specialized;
using JewelryWorkshop.Models;
using JewelryWorkshop.Repositories;
using JewelryWorkshop.Views;

namespace JewelryWorkshop.Controllers;

/// <summary>
/// Отдельный контроллер MVC для окна добавления нового клиента (ЛР3, пункт 2).
/// Выполняет валидацию входных данных, добавление в репозиторий и уведомление главного окна через Наблюдатель.
/// </summary>
public class AddClientController
{
    private const int DefaultPageSize = 5;

    private readonly Client_rep_base _repository;
    private readonly AddClientWindowView _addView;

    public AddClientController(Client_rep_base repository, AddClientWindowView addView)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(addView);

        _repository = repository;
        _addView = addView;
    }

    /// <summary>
    /// Открытие окна/вкладки добавления клиента (GET /add).
    /// </summary>
    public string HandleGetForm(NameValueCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);

        int returnPage = 1;
        if (int.TryParse(query["returnPage"], out int parsedPage) && parsedPage >= 1)
        {
            returnPage = parsedPage;
        }

        _addView.Reset(returnPage);
        return _addView.RenderHtml();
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

        string lastName = formData["lastName"]?.Trim() ?? string.Empty;
        string firstName = formData["firstName"]?.Trim() ?? string.Empty;
        string middleName = formData["middleName"]?.Trim() ?? string.Empty;
        string phone = formData["phone"]?.Trim() ?? string.Empty;
        string email = formData["email"]?.Trim() ?? string.Empty;
        string passport = formData["passportSeriesNumber"]?.Trim() ?? string.Empty;
        string address = formData["address"]?.Trim() ?? string.Empty;

        _addView.ReturnPage = returnPage;
        _addView.LastName = lastName;
        _addView.FirstName = firstName;
        _addView.MiddleName = middleName;
        _addView.Phone = phone;
        _addView.Email = email;
        _addView.PassportSeriesNumber = passport;
        _addView.Address = address;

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

            _addView.ErrorMessage = null;
            _addView.IsSavedSuccessfully = true;
        }
        catch (ArgumentException ex)
        {
            _addView.IsSavedSuccessfully = false;
            _addView.ErrorMessage = $"Ошибка валидации: {ex.Message}";
        }
        catch (Exception ex)
        {
            _addView.IsSavedSuccessfully = false;
            _addView.ErrorMessage = $"Ошибка сохранения в БД (проверьте уникальность телефона и паспорта): {ex.Message}";
        }

        return _addView.RenderHtml();
    }
}
