namespace JewelryWorkshop.Observer;

/// <summary>
/// Интерфейс Наблюдаемого субъекта (Observable / Subject) для репозитория (ЛР3, пункт 1).
/// </summary>
public interface IObservableRepository
{
    /// <summary>
    /// Подписать наблюдателя на уведомления репозитория.
    /// </summary>
    void Attach(IRepositoryObserver observer);

    /// <summary>
    /// Отписать наблюдателя от уведомлений репозитория.
    /// </summary>
    void Detach(IRepositoryObserver observer);

    /// <summary>
    /// Уведомить всех наблюдателей об обновлении краткого списка (страница k, размер n).
    /// </summary>
    void NotifyListUpdated(int k, int n);

    /// <summary>
    /// Уведомить всех наблюдателей о получении полной информации о клиенте по ID.
    /// </summary>
    void NotifyClientDetailsLoaded(int id);
}
