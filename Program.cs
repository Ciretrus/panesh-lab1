using System.Collections.Specialized;
using JewelryWorkshop.Controllers;
using JewelryWorkshop.Models;
using JewelryWorkshop.Repositories;
using JewelryWorkshop.Views;
using JewelryWorkshop.Web;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Лабораторная работа 3: Пункт 4 (Единый класс окна ClientFormWindowView и два контроллера) ===\n");

// Инициализируем Модель (Репозиторий БД через Адаптер в иерархии Client_rep_base)
var dbRepo = new Client_rep_DB();
Client_rep_base repository = new Client_rep_DB_Adapter(dbRepo);

// Если таблица пуста — добавим начальные демонстрационные данные
if (repository.GetCount() == 0)
{
    repository.Add(new Client(1, "Яковлев", "Яков", "Яковлевич", "+79990001122", "yakov@mail.ru", "0315 111222", "г. Краснодар, ул. Северная, 1"));
    repository.Add(new Client(1, "Алексеев", "Алексей", "Алексеевич", "+79990002233", "alex@mail.ru", "0315 222333", "г. Сочи, ул. Морская, 15"));
    repository.Add(new Client(1, "Борисов", "Борис", null, "+79990003344", null, "0315 333444", "г. Анапа, пр. Революции, 8"));
    repository.Add(new Client(1, "Викторов", "Виктор", "Викторович", "+79990004455", "viktor@mail.ru", "0315 444555", "г. Новороссийск, наб. Адмирала Серебрякова, 5"));
}

// Один класс окна формы (ClientFormWindowView), управляемый двумя разными контроллерами (AddClientController и EditClientController)
var mainView = new MainWindowView();
var detailsView = new ClientDetailsView();
var formWindowView = new ClientFormWindowView();

var mainController = new MainController(repository, mainView, detailsView);
var addClientController = new AddClientController(repository, formWindowView);
var editClientController = new EditClientController(repository, formWindowView);

if (args.Contains("--verify"))
{
    int firstId = repository.Get_k_n_short_list(1, 1)[0].Id;
    string addHtml = addClientController.HandleGetForm(new NameValueCollection { ["returnPage"] = "1" });
    string editHtml = editClientController.HandleGetForm(new NameValueCollection
    {
        ["id"] = firstId.ToString(),
        ["returnPage"] = "1"
    });
    Console.WriteLine($"[VERIFY] Единое окно в режиме добавления (пустые поля): {addHtml.Contains("Добавление нового клиента", StringComparison.Ordinal)}");
    Console.WriteLine($"[VERIFY] Единое окно в режиме редактирования (заполненные поля): {editHtml.Contains($"Редактирование клиента #{firstId}", StringComparison.Ordinal)}");
    return;
}

const string url = "http://localhost:5000/";
using var server = new SimpleHttpServer(url, mainController, addClientController, editClientController);
using var cts = new CancellationTokenSource();

Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
    server.Stop();
};

Console.WriteLine($"Сервер запущен: {url}");
Console.WriteLine("Откройте ссылку в браузере. Для остановки нажмите Ctrl+C.");
await server.StartAsync(cts.Token).ConfigureAwait(false);
