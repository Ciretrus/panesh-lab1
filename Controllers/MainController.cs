using System.Collections.Specialized;
using JewelryWorkshop.Repositories;
using JewelryWorkshop.Views;

namespace JewelryWorkshop.Controllers;

/// <summary>
/// Главный контроллер MVC (ЛР3, пункты 1-7).
/// Содержит всю логику координации между Репозиторием (Model) и Окнами отображения (View),
/// включая сортировку с использованием метода SortByField() из ЛР2.
/// </summary>
public class MainController
{
    private const int DefaultPageSize = 5;

    private readonly Client_rep_base _repository;
    private readonly MainWindowView _mainView;
    private readonly ClientDetailsView _detailsView;

    public MainController(Client_rep_base repository, MainWindowView mainView, ClientDetailsView detailsView)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(mainView);
        ArgumentNullException.ThrowIfNull(detailsView);

        _repository = repository;
        _mainView = mainView;
        _detailsView = detailsView;

        // Подписываем окна (View) как наблюдателей на события репозитория (Model)
        _repository.Attach(_mainView);
        _repository.Attach(_detailsView);
    }

    /// <summary>
    /// Обработка открытия главной страницы (таблица краткой информации + сортировка + опциональное модальное окно).
    /// </summary>
    public string HandleMainPage(NameValueCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);

        int page = 1;
        if (int.TryParse(query["page"], out int parsedPage) && parsedPage >= 1)
        {
            page = parsedPage;
        }

        _mainView.StatusMessage = null;
        _mainView.ErrorMessage = null;

        // Обработка сортировки с использованием написанного в ЛР2 метода SortByField()
        string? sortParam = query["sort"];
        if (!string.IsNullOrWhiteSpace(sortParam))
        {
            ApplySorting(sortParam);
        }

        RefreshMainViewPage(page);

        // Если запрошен просмотр полной информации во всплывающем окне поверх главного
        if (int.TryParse(query["detailsId"], out int detailsId))
        {
            _repository.NotifyClientDetailsLoaded(detailsId);
        }
        else
        {
            _mainView.ClearDetailsModal();
        }

        return _mainView.RenderHtml();
    }

    /// <summary>
    /// Обработка открытия отдельной вкладки с полной информацией о клиенте.
    /// Данные поступают в ClientDetailsView от репозитория через паттерн Наблюдатель.
    /// </summary>
    public string HandleDetailsTab(NameValueCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (int.TryParse(query["id"], out int clientId))
        {
            _repository.NotifyClientDetailsLoaded(clientId);
        }
        else
        {
            _detailsView.OnClientDetailsLoaded(null);
        }

        return _detailsView.RenderHtml();
    }

    /// <summary>
    /// Обработка удаления клиента по ID (ЛР3, пункт 5) с обновлением главного окна через паттерн Наблюдатель.
    /// </summary>
    public string HandleDeleteClient(NameValueCollection parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);

        int returnPage = 1;
        if (int.TryParse(parameters["returnPage"], out int parsedPage) && parsedPage >= 1)
        {
            returnPage = parsedPage;
        }

        _mainView.StatusMessage = null;
        _mainView.ErrorMessage = null;

        if (int.TryParse(parameters["id"], out int clientId))
        {
            try
            {
                bool deleted = _repository.DeleteById(clientId);
                if (deleted)
                {
                    _repository.WriteAll();
                    _mainView.StatusMessage = $"Клиент #{clientId} успешно удалён.";
                }
                else
                {
                    _mainView.ErrorMessage = $"Клиент #{clientId} не найден.";
                }
            }
            catch (Exception)
            {
                _mainView.ErrorMessage = $"Невозможно удалить клиента #{clientId}: на него оформлены заказы в мастерской.";
            }
        }
        else
        {
            _mainView.ErrorMessage = "Некорректный ID клиента для удаления.";
        }

        _mainView.ClearDetailsModal();
        RefreshMainViewPage(returnPage);
        return _mainView.RenderHtml();
    }

    private void ApplySorting(string sortMode)
    {
        if (string.Equals(sortMode, "field", StringComparison.OrdinalIgnoreCase))
        {
            _repository.SortByField();
            _repository.WriteAll();
            _mainView.CurrentSort = "field";
            _mainView.StatusMessage = "Список отсортирован по фамилии (А–Я) с использованием метода SortByField() из ЛР2.";
        }
        else if (string.Equals(sortMode, "id", StringComparison.OrdinalIgnoreCase))
        {
            _repository.SortById();
            _repository.WriteAll();
            _mainView.CurrentSort = "id";
            _mainView.StatusMessage = "Список отсортирован по ID.";
        }
    }

    private void RefreshMainViewPage(int requestedPage)
    {
        int totalCount = _repository.GetCount();
        int totalPages = Math.Max(1, (int)Math.Ceiling((double)totalCount / DefaultPageSize));
        int page = Math.Clamp(requestedPage, 1, totalPages);

        _mainView.CurrentPage = page;
        _mainView.PageSize = DefaultPageSize;
        _mainView.TotalPages = totalPages;

        // Репозиторий уведомляет наблюдателей (MainWindowView) о списке k-й страницы из n элементов
        _repository.NotifyListUpdated(page, DefaultPageSize);
    }
}
