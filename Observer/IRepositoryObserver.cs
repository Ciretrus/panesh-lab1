using JewelryWorkshop.Models;

namespace JewelryWorkshop.Observer;

/// <summary>
/// Интерфейс Наблюдателя (Observer), получающего уведомления от репозитория (ЛР3, пункт 1).
/// </summary>
public interface IRepositoryObserver
{
    /// <summary>
    /// Уведомление об обновлении краткого списка клиентов.
    /// </summary>
    void OnClientsListUpdated(IReadOnlyList<ClientShort> shortClients, int totalCount);

    /// <summary>
    /// Уведомление о загрузке полной информации по конкретному клиенту.
    /// </summary>
    void OnClientDetailsLoaded(Client? client);
}
