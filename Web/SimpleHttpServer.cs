using System.Collections.Specialized;
using System.Net;
using System.Text;
using System.Web;
using JewelryWorkshop.Controllers;

namespace JewelryWorkshop.Web;

/// <summary>
/// Легковесный HTTP-сервер без использования внешних web-фреймворков (на базе стандартного HttpListener).
/// Перенаправляет HTTP-запросы в контроллеры MVC (ЛР3, пункты 1-5).
/// </summary>
public sealed class SimpleHttpServer : IDisposable
{
    private readonly HttpListener _listener = new();
    private readonly MainController _mainController;
    private readonly AddClientController _addClientController;
    private readonly EditClientController _editClientController;

    public SimpleHttpServer(
        string prefix,
        MainController mainController,
        AddClientController addClientController,
        EditClientController editClientController)
    {
        if (string.IsNullOrWhiteSpace(prefix))
            throw new ArgumentException("Префикс URL не может быть пустым.", nameof(prefix));

        ArgumentNullException.ThrowIfNull(mainController);
        ArgumentNullException.ThrowIfNull(addClientController);
        ArgumentNullException.ThrowIfNull(editClientController);

        _listener.Prefixes.Add(prefix);
        _mainController = mainController;
        _addClientController = addClientController;
        _editClientController = editClientController;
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
            string path = request.Url?.AbsolutePath ?? "/";
            string method = request.HttpMethod.ToUpperInvariant();
            string html;
            int statusCode = 200;

            if (string.Equals(path, "/", StringComparison.OrdinalIgnoreCase))
            {
                html = _mainController.HandleMainPage(request.QueryString);
            }
            else if (string.Equals(path, "/details", StringComparison.OrdinalIgnoreCase))
            {
                html = _mainController.HandleDetailsTab(request.QueryString);
            }
            else if (string.Equals(path, "/add", StringComparison.OrdinalIgnoreCase))
            {
                if (method == "POST")
                {
                    NameValueCollection formData = ReadFormData(request);
                    html = _addClientController.HandlePostForm(formData);
                }
                else
                {
                    html = _addClientController.HandleGetForm(request.QueryString);
                }
            }
            else if (string.Equals(path, "/edit", StringComparison.OrdinalIgnoreCase))
            {
                if (method == "POST")
                {
                    NameValueCollection formData = ReadFormData(request);
                    html = _editClientController.HandlePostForm(formData);
                }
                else
                {
                    html = _editClientController.HandleGetForm(request.QueryString);
                }
            }
            else if (string.Equals(path, "/delete", StringComparison.OrdinalIgnoreCase))
            {
                NameValueCollection parameters = method == "POST"
                    ? ReadFormData(request)
                    : request.QueryString;
                html = _mainController.HandleDeleteClient(parameters);
            }
            else
            {
                statusCode = 404;
                html = "<html><body><h1>404 — Страница не найдена</h1><a href=\"/\">На главную</a></body></html>";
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
