using System.Collections.Specialized;
using JewelryWorkshop.Controllers;
using JewelryWorkshop.Models;
using JewelryWorkshop.Repositories;
using JewelryWorkshop.Views;
using JewelryWorkshop.Web;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Лабораторная работа 3: Пункт 1 (Web-приложение MVC без фреймворка + Паттерн Наблюдатель) ===\n");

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

// Инициализируем Представления (Views — без бизнес-логики) и Контроллер (MainController)
var mainView = new MainWindowView();
var detailsView = new ClientDetailsView();
var mainController = new MainController(repository, mainView, detailsView);

if (args.Contains("--verify"))
{
    string mainHtml = mainController.HandleMainPage(new NameValueCollection { ["page"] = "1" });
    string detailsHtml = mainController.HandleDetailsTab(new NameValueCollection { ["id"] = "1" });
    Console.WriteLine($"[VERIFY] Главная страница успешно сформирована ({mainHtml.Length} символов).");
    Console.WriteLine($"[VERIFY] Вкладка полной информации о клиенте успешно сформирована через паттерн Наблюдатель ({detailsHtml.Length} символов).");
    return;
}

const string url = "http://localhost:5000/";
using var server = new SimpleHttpServer(url, mainController);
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
