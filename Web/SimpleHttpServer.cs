using System.Collections.Specialized;
using System.Net;
using System.Text;
using System.Web;
using JewelryWorkshop.Controllers;

namespace JewelryWorkshop.Web;

/// <summary>
/// Легковесный HTTP-сервер без использования внешних web-фреймворков (на базе стандартного HttpListener).
/// Маршрутизирует запросы ко всем контроллерам MVC предметной области "Ювелирная мастерская" (ЛР3–ЛР4).
/// </summary>
public sealed class SimpleHttpServer : IDisposable
{
    private readonly HttpListener _listener = new();
    private readonly MainController _mainController;
    private readonly AddClientController _addClientController;
    private readonly EditClientController _editClientController;
    private readonly MaterialController _materialController;
    private readonly ProductTypeController _productTypeController;
    private readonly OrderController _orderController;

    public SimpleHttpServer(
        string prefix,
        MainController mainController,
        AddClientController addClientController,
        EditClientController editClientController,
        MaterialController materialController,
        ProductTypeController productTypeController,
        OrderController orderController)
    {
        if (string.IsNullOrWhiteSpace(prefix))
            throw new ArgumentException("Префикс URL не может быть пустым.", nameof(prefix));

        ArgumentNullException.ThrowIfNull(mainController);
        ArgumentNullException.ThrowIfNull(addClientController);
        ArgumentNullException.ThrowIfNull(editClientController);
        ArgumentNullException.ThrowIfNull(materialController);
        ArgumentNullException.ThrowIfNull(productTypeController);
        ArgumentNullException.ThrowIfNull(orderController);

        _listener.Prefixes.Add(prefix);
        _mainController = mainController;
        _addClientController = addClientController;
        _editClientController = editClientController;
        _materialController = materialController;
        _productTypeController = productTypeController;
        _orderController = orderController;
    }

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        _listener.Start();

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                HttpListenerContext context = await _listener.GetContextAsync().ConfigureAwait(false);
                ProcessRequest(context);
            }
        }
        catch (HttpListenerException) when (cancellationToken.IsCancellationRequested)
        {
            // Корректная остановка слушателя
        }
        catch (ObjectDisposedException) when (cancellationToken.IsCancellationRequested)
        {
            // Корректная остановка слушателя
        }
    }

    public void Stop()
    {
        if (_listener.IsListening)
        {
            _listener.Stop();
        }
    }

    private void ProcessRequest(HttpListenerContext context)
    {
        HttpListenerRequest request = context.Request;
        HttpListenerResponse response = context.Response;

        try
        {
            string path = (request.Url?.AbsolutePath ?? "/").TrimEnd('/');
            if (string.IsNullOrEmpty(path))
            {
                path = "/";
            }

            string method = request.HttpMethod.ToUpperInvariant();
            string html;
            int statusCode = 200;

            switch (path.ToLowerInvariant())
            {
                // --- Клиенты (ЛР3) ---
                case "/":
                    html = _mainController.HandleMainPage(request.QueryString);
                    break;
                case "/details":
                    html = _mainController.HandleDetailsTab(request.QueryString);
                    break;
                case "/add":
                    html = method == "POST"
                        ? _addClientController.HandlePostForm(ReadFormData(request))
                        : _addClientController.HandleGetForm(request.QueryString);
                    break;
                case "/edit":
                    html = method == "POST"
                        ? _editClientController.HandlePostForm(ReadFormData(request))
                        : _editClientController.HandleGetForm(request.QueryString);
                    break;
                case "/delete":
                    html = _mainController.HandleDeleteClient(method == "POST" ? ReadFormData(request) : request.QueryString);
                    break;

                // --- Материалы (ЛР4) ---
                case "/materials":
                    html = _materialController.HandleList();
                    break;
                case "/materials/add":
                    html = method == "POST"
                        ? _materialController.HandlePostAdd(ReadFormData(request))
                        : _materialController.HandleGetAdd();
                    break;
                case "/materials/edit":
                    html = method == "POST"
                        ? _materialController.HandlePostEdit(ReadFormData(request))
                        : _materialController.HandleGetEdit(request.QueryString);
                    break;
                case "/materials/delete":
                    html = _materialController.HandleDelete(method == "POST" ? ReadFormData(request) : request.QueryString);
                    break;

                // --- Типы изделий (ЛР4) ---
                case "/product-types":
                    html = _productTypeController.HandleList();
                    break;
                case "/product-types/add":
                    html = method == "POST"
                        ? _productTypeController.HandlePostAdd(ReadFormData(request))
                        : _productTypeController.HandleGetAdd();
                    break;
                case "/product-types/edit":
                    html = method == "POST"
                        ? _productTypeController.HandlePostEdit(ReadFormData(request))
                        : _productTypeController.HandleGetEdit(request.QueryString);
                    break;
                case "/product-types/delete":
                    html = _productTypeController.HandleDelete(method == "POST" ? ReadFormData(request) : request.QueryString);
                    break;

                // --- Заказы (ЛР4) ---
                case "/orders":
                    html = _orderController.HandleList(request.QueryString);
                    break;
                case "/orders/add":
                    html = method == "POST"
                        ? _orderController.HandlePostAdd(ReadFormData(request))
                        : _orderController.HandleGetAdd();
                    break;
                case "/orders/edit":
                    html = method == "POST"
                        ? _orderController.HandlePostEdit(ReadFormData(request))
                        : _orderController.HandleGetEdit(request.QueryString);
                    break;
                case "/orders/delete":
                    html = _orderController.HandleDelete(method == "POST" ? ReadFormData(request) : request.QueryString);
                    break;

                default:
                    statusCode = 404;
                    html = "<html><body><h1>404 — Страница не найдена</h1><a href=\"/\">На главную</a></body></html>";
                    break;
            }

            WriteHtmlResponse(response, html, statusCode);
        }
        catch (Exception ex)
        {
            string errorHtml = $"<html><body><h1>Ошибка: {WebUtility.HtmlEncode(ex.Message)}</h1><a href=\"/\">На главную</a></body></html>";
            WriteHtmlResponse(response, errorHtml, 500);
        }
    }

    private static NameValueCollection ReadFormData(HttpListenerRequest request)
    {
        if (!request.HasEntityBody)
        {
            return new NameValueCollection();
        }

        using var reader = new StreamReader(request.InputStream, request.ContentEncoding ?? Encoding.UTF8);
        string body = reader.ReadToEnd();
        return HttpUtility.ParseQueryString(body, Encoding.UTF8);
    }

    private static void WriteHtmlResponse(HttpListenerResponse response, string html, int statusCode)
    {
        byte[] buffer = Encoding.UTF8.GetBytes(html);
        response.StatusCode = statusCode;
        response.ContentType = "text/html; charset=utf-8";
        response.ContentLength64 = buffer.Length;
        response.OutputStream.Write(buffer, 0, buffer.Length);
        response.OutputStream.Close();
    }

    public void Dispose()
    {
        Stop();
        _listener.Close();
    }
}
