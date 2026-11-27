using System.Collections.Specialized;
using JewelryWorkshop.Repositories;
using JewelryWorkshop.Views;

namespace JewelryWorkshop.Controllers;

/// <summary>
/// Главный контроллер MVC (ЛР3, пункт 1).
/// Содержит всю логику координации между Репозиторием (Model) и Окнами отображения (View).
/// Подписывает представления на репозиторий через паттерн Наблюдатель.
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
    /// Обработка открытия главной страницы (таблица краткой информации + опциональное модальное окно полной информации).
    /// </summary>
    public string HandleMainPage(NameValueCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);

        int page = 1;
        if (int.TryParse(query["page"], out int parsedPage) && parsedPage >= 1)
        {
            page = parsedPage;
        }

        int totalCount = _repository.GetCount();
        int totalPages = Math.Max(1, (int)Math.Ceiling((double)totalCount / DefaultPageSize));
        if (page > totalPages)
        {
            page = totalPages;
        }

        _mainView.CurrentPage = page;
        _mainView.PageSize = DefaultPageSize;
        _mainView.TotalPages = totalPages;

        // Репозиторий уведомляет наблюдателей (MainWindowView) о списке k-й страницы из n элементов
        _repository.NotifyListUpdated(page, DefaultPageSize);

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
}
