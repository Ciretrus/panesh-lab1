using System.Collections.Specialized;
using JewelryWorkshop.Controllers;
using JewelryWorkshop.Models;
using JewelryWorkshop.Repositories;
using JewelryWorkshop.Views;
using JewelryWorkshop.Web;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Лабораторная работа 4: Законченное MVC web-приложение «Ювелирная мастерская» ===\n");

// 1. Общее Singleton-подключение к PostgreSQL (ЛР2)
DatabaseConnection db = DatabaseConnection.GetInstance();

// 2. Репозитории всех 4 сущностей предметной области
var clientDbRepo = new Client_rep_DB(db);
Client_rep_base clientRepository = new Client_rep_DB_Adapter(clientDbRepo);
var materialRepository = new Material_rep_DB(db);
var productTypeRepository = new ProductType_rep_DB(db);
var orderRepository = new Order_rep_DB(db);

// 3. Начальное наполнение БД демонстрационными данными (если таблицы пусты)
if (clientRepository.GetCount() == 0)
{
    clientRepository.Add(new Client(1, "Яковлев", "Яков", "Яковлевич", "+79990001122", "yakov@mail.ru", "0315 111222", "г. Краснодар, ул. Северная, 1"));
    clientRepository.Add(new Client(1, "Алексеев", "Алексей", "Алексеевич", "+79990002233", "alex@mail.ru", "0315 222333", "г. Сочи, ул. Морская, 15"));
    clientRepository.Add(new Client(1, "Борисов", "Борис", null, "+79990003344", null, "0315 333444", "г. Анапа, пр. Революции, 8"));
    clientRepository.Add(new Client(1, "Викторов", "Виктор", "Викторович", "+79990004455", "viktor@mail.ru", "0315 444555", "г. Новороссийск, наб. Адмирала Серебрякова, 5"));
}

if (materialRepository.GetCount() == 0)
{
    materialRepository.Add(new Material(1, "Золото 585", 5200.00m));
    materialRepository.Add(new Material(1, "Серебро 925", 180.00m));
    materialRepository.Add(new Material(1, "Платина 950", 7800.00m));
    materialRepository.Add(new Material(1, "Бриллиант (карат)", 95000.00m));
}

if (productTypeRepository.GetCount() == 0)
{
    productTypeRepository.Add(new ProductType(1, "Кольцо", 3500.00m));
    productTypeRepository.Add(new ProductType(1, "Серьги", 4800.00m));
    productTypeRepository.Add(new ProductType(1, "Браслет", 6200.00m));
    productTypeRepository.Add(new ProductType(1, "Брошь", 5500.00m));
}

if (orderRepository.GetCount() == 0)
{
    List<Client> clients = clientRepository.ReadAll();
    List<Material> materials = materialRepository.GetAll();
    List<ProductType> types = productTypeRepository.GetAll();

    if (clients.Count > 0 && materials.Count > 0 && types.Count > 0)
    {
        decimal weight1 = 4.250m;
        decimal price1 = Order.CalculateTotalPrice(weight1, materials[0].UnitPrice, types[0].BaseWorkPrice);
        orderRepository.Add(new Order(1, clients[0].Id, types[0].Id, materials[0].Id, DateOnly.FromDateTime(DateTime.Today), weight1, price1, "В работе"));

        if (clients.Count > 1 && materials.Count > 1 && types.Count > 1)
        {
            decimal weight2 = 8.500m;
            decimal price2 = Order.CalculateTotalPrice(weight2, materials[1].UnitPrice, types[1].BaseWorkPrice);
            orderRepository.Add(new Order(1, clients[1].Id, types[1].Id, materials[1].Id, DateOnly.FromDateTime(DateTime.Today.AddDays(-2)), weight2, price2, "Готов"));
        }
    }
}

// 4. Представления (Views — без бизнес-логики)
var mainView = new MainWindowView();
var detailsView = new ClientDetailsView();
var clientFormView = new ClientFormWindowView();
var materialListView = new MaterialListView();
var materialFormView = new MaterialFormView();
var productTypeListView = new ProductTypeListView();
var productTypeFormView = new ProductTypeFormView();
var orderListView = new OrderListView();
var orderFormView = new OrderFormView();

// 5. Контроллеры MVC
var mainController = new MainController(clientRepository, mainView, detailsView);
var addClientController = new AddClientController(clientRepository, clientFormView);
var editClientController = new EditClientController(clientRepository, clientFormView);
var materialController = new MaterialController(materialRepository, materialListView, materialFormView);
var productTypeController = new ProductTypeController(productTypeRepository, productTypeListView, productTypeFormView);
var orderController = new OrderController(orderRepository, clientRepository, productTypeRepository, materialRepository, orderListView, orderFormView);

if (args.Contains("--verify"))
{
    string clientsHtml = mainController.HandleMainPage(new NameValueCollection { ["page"] = "1" });
    string materialsHtml = materialController.HandleList();
    string typesHtml = productTypeController.HandleList();
    string ordersHtml = orderController.HandleList(new NameValueCollection { ["sort"] = "price" });

    Console.WriteLine($"[VERIFY] Клиенты ({clientRepository.GetCount()} шт.): HTML {clientsHtml.Length} символов");
    Console.WriteLine($"[VERIFY] Материалы ({materialRepository.GetCount()} шт.): HTML {materialsHtml.Length} символов");
    Console.WriteLine($"[VERIFY] Типы изделий ({productTypeRepository.GetCount()} шт.): HTML {typesHtml.Length} символов");
    Console.WriteLine($"[VERIFY] Заказы ({orderRepository.GetCount()} шт.): HTML {ordersHtml.Length} символов");
    foreach (Order o in orderRepository.GetAll("price"))
    {
        Console.WriteLine($"  {o}");
    }

    return;
}

const string url = "http://localhost:5000/";
using var server = new SimpleHttpServer(
    url,
    mainController,
    addClientController,
    editClientController,
    materialController,
    productTypeController,
    orderController);

using var cts = new CancellationTokenSource();

Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
    server.Stop();
};

Console.WriteLine($"Сервер запущен: {url}");
Console.WriteLine("Разделы: / (Клиенты), /materials (Материалы), /product-types (Типы изделий), /orders (Заказы)");
Console.WriteLine("Для остановки нажмите Ctrl+C.");
await server.StartAsync(cts.Token).ConfigureAwait(false);
