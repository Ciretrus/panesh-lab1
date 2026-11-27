using System.Net;
using System.Text;
using JewelryWorkshop.Controllers;

namespace JewelryWorkshop.Web;

/// <summary>
/// Легковесный HTTP-сервер без использования внешних web-фреймворков (на базе стандартного HttpListener).
/// Перенаправляет HTTP-запросы в контроллер MVC (ЛР3, пункт 1).
/// </summary>
public sealed class SimpleHttpServer : IDisposable
{
    private readonly HttpListener _listener = new();
    private readonly MainController _mainController;

    public SimpleHttpServer(string prefix, MainController mainController)
    {
        if (string.IsNullOrWhiteSpace(prefix))
            throw new ArgumentException("Префикс URL не может быть пустым.", nameof(prefix));

        ArgumentNullException.ThrowIfNull(mainController);

        _listener.Prefixes.Add(prefix);
        _mainController = mainController;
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
