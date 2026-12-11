using System.Collections.Specialized;
using System.Globalization;
using JewelryWorkshop.Models;
using JewelryWorkshop.Repositories;
using JewelryWorkshop.Views;

namespace JewelryWorkshop.Controllers;

/// <summary>
/// Контроллер MVC для управления заказами ювелирной мастерской (ЛР4).
/// Координирует работу с репозиториями заказов, клиентов, типов изделий и материалов,
/// автоматически рассчитывает итоговую стоимость заказа (вес × цена материала + стоимость работы).
/// </summary>
public class OrderController
{
    private readonly Order_rep_DB _orderRepository;
    private readonly Client_rep_base _clientRepository;
    private readonly ProductType_rep_DB _productTypeRepository;
    private readonly Material_rep_DB _materialRepository;
    private readonly OrderListView _listView;
    private readonly OrderFormView _formView;

    public OrderController(
        Order_rep_DB orderRepository,
        Client_rep_base clientRepository,
        ProductType_rep_DB productTypeRepository,
        Material_rep_DB materialRepository,
        OrderListView listView,
        OrderFormView formView)
    {
        ArgumentNullException.ThrowIfNull(orderRepository);
        ArgumentNullException.ThrowIfNull(clientRepository);
        ArgumentNullException.ThrowIfNull(productTypeRepository);
        ArgumentNullException.ThrowIfNull(materialRepository);
        ArgumentNullException.ThrowIfNull(listView);
        ArgumentNullException.ThrowIfNull(formView);

        _orderRepository = orderRepository;
        _clientRepository = clientRepository;
        _productTypeRepository = productTypeRepository;
        _materialRepository = materialRepository;
        _listView = listView;
        _formView = formView;
    }

    public string HandleList(NameValueCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);

        string sort = query["sort"] ?? "id";
        _listView.CurrentSort = sort;
        _listView.StatusMessage = null;
        _listView.ErrorMessage = null;
        RefreshList(sort);
        return _listView.RenderHtml();
    }

    public string HandleGetAdd()
    {
        LoadLookupsIntoForm();

        _formView.Title = "Оформление нового заказа";
        _formView.FormAction = "/orders/add";
        _formView.SubmitButtonText = "Оформить заказ";
        _formView.OrderId = null;
        _formView.SelectedClientId = _formView.Clients.Count > 0 ? _formView.Clients[0].Id : 0;
        _formView.SelectedProductTypeId = _formView.ProductTypes.Count > 0 ? _formView.ProductTypes[0].Id : 0;
        _formView.SelectedMaterialId = _formView.Materials.Count > 0 ? _formView.Materials[0].Id : 0;
        _formView.OrderDate = DateOnly.FromDateTime(DateTime.Today).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        _formView.WeightGrams = string.Empty;
        _formView.Status = "Принят";
        _formView.ErrorMessage = null;

        if (_formView.Clients.Count == 0 || _formView.ProductTypes.Count == 0 || _formView.Materials.Count == 0)
        {
            _formView.ErrorMessage = "Для оформления заказа в базе должны быть хотя бы один клиент, один тип изделия и один материал.";
        }

        return _formView.RenderHtml();
    }

    public string HandlePostAdd(NameValueCollection formData)
    {
        ArgumentNullException.ThrowIfNull(formData);

        LoadLookupsIntoForm();
        _formView.Title = "Оформление нового заказа";
        _formView.FormAction = "/orders/add";
        _formView.SubmitButtonText = "Оформить заказ";
        _formView.OrderId = null;

        if (!TryBuildOrderFromForm(1, formData, out Order? order, out string? error))
        {
            _formView.ErrorMessage = error;
            return _formView.RenderHtml();
        }

        try
        {
            _orderRepository.Add(order!);
            _listView.StatusMessage = $"Заказ #{order!.Id} успешно оформлен (итоговая стоимость: {order.TotalPrice:F2} руб.).";
            _listView.ErrorMessage = null;
            RefreshList(_listView.CurrentSort);
            return _listView.RenderHtml();
        }
        catch (Exception ex)
        {
            _formView.ErrorMessage = $"Ошибка сохранения заказа: {ex.Message}";
            return _formView.RenderHtml();
        }
    }

    public string HandleGetEdit(NameValueCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (!int.TryParse(query["id"], out int id))
        {
            _listView.ErrorMessage = "Некорректный ID заказа.";
            _listView.StatusMessage = null;
            RefreshList(_listView.CurrentSort);
            return _listView.RenderHtml();
        }

        Order? order = _orderRepository.GetById(id);
        if (order is null)
        {
            _listView.ErrorMessage = $"Заказ #{id} не найден.";
            _listView.StatusMessage = null;
            RefreshList(_listView.CurrentSort);
            return _listView.RenderHtml();
        }

        LoadLookupsIntoForm();
        _formView.Title = $"Редактирование заказа #{order.Id}";
        _formView.FormAction = "/orders/edit";
        _formView.SubmitButtonText = "Сохранить изменения";
        _formView.OrderId = order.Id;
        _formView.SelectedClientId = order.ClientId;
        _formView.SelectedProductTypeId = order.ProductTypeId;
        _formView.SelectedMaterialId = order.MaterialId;
        _formView.OrderDate = order.OrderDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        _formView.WeightGrams = order.WeightGrams.ToString("F3", CultureInfo.InvariantCulture);
        _formView.Status = order.Status;
        _formView.ErrorMessage = null;
        return _formView.RenderHtml();
    }

    public string HandlePostEdit(NameValueCollection formData)
    {
        ArgumentNullException.ThrowIfNull(formData);

        if (!int.TryParse(formData["id"], out int id) || id <= 0)
        {
            _listView.ErrorMessage = "Некорректный ID заказа.";
            _listView.StatusMessage = null;
            RefreshList(_listView.CurrentSort);
            return _listView.RenderHtml();
        }

        LoadLookupsIntoForm();
        _formView.Title = $"Редактирование заказа #{id}";
        _formView.FormAction = "/orders/edit";
        _formView.SubmitButtonText = "Сохранить изменения";
        _formView.OrderId = id;

        if (!TryBuildOrderFromForm(id, formData, out Order? updatedOrder, out string? error))
        {
            _formView.ErrorMessage = error;
            return _formView.RenderHtml();
        }

        try
        {
            bool replaced = _orderRepository.ReplaceById(id, updatedOrder!);
            _listView.StatusMessage = replaced
                ? $"Заказ #{id} успешно обновлён (пересчитанная цена: {updatedOrder!.TotalPrice:F2} руб.)."
                : null;
            _listView.ErrorMessage = replaced ? null : $"Заказ #{id} не найден.";
            RefreshList(_listView.CurrentSort);
            return _listView.RenderHtml();
        }
        catch (Exception ex)
        {
            _formView.ErrorMessage = $"Ошибка обновления заказа: {ex.Message}";
            return _formView.RenderHtml();
        }
    }

    public string HandleDelete(NameValueCollection parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);

        _listView.StatusMessage = null;
        _listView.ErrorMessage = null;

        if (int.TryParse(parameters["id"], out int id))
        {
            bool deleted = _orderRepository.DeleteById(id);
            if (deleted)
            {
                _listView.StatusMessage = $"Заказ #{id} успешно удалён.";
            }
            else
            {
                _listView.ErrorMessage = $"Заказ #{id} не найден.";
            }
        }
        else
        {
            _listView.ErrorMessage = "Некорректный ID заказа.";
        }

        RefreshList(_listView.CurrentSort);
        return _listView.RenderHtml();
    }

    private bool TryBuildOrderFromForm(int orderId, NameValueCollection formData, out Order? order, out string? error)
    {
        order = null;
        error = null;

        bool hasClientId = int.TryParse(formData["clientId"], out int clientId);
        bool hasProductTypeId = int.TryParse(formData["productTypeId"], out int productTypeId);
        bool hasMaterialId = int.TryParse(formData["materialId"], out int materialId);
        string dateRaw = formData["orderDate"]?.Trim() ?? string.Empty;
        string weightRaw = formData["weightGrams"]?.Trim().Replace(',', '.') ?? string.Empty;
        string status = formData["status"]?.Trim() ?? "Принят";

        _formView.SelectedClientId = clientId;
        _formView.SelectedProductTypeId = productTypeId;
        _formView.SelectedMaterialId = materialId;
        _formView.OrderDate = dateRaw;
        _formView.WeightGrams = weightRaw;
        _formView.Status = status;

        if (!hasClientId || !hasProductTypeId || !hasMaterialId)
        {
            error = "Необходимо выбрать корректных клиента, тип изделия и материал.";
            return false;
        }

        if (!DateOnly.TryParseExact(dateRaw, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly orderDate))
        {
            error = "Дата заказа имеет неверный формат (ожидается ГГГГ-ММ-ДД).";
            return false;
        }

        if (!decimal.TryParse(weightRaw, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal weightGrams))
        {
            error = "Вес изделия должен быть корректным числом в граммах.";
            return false;
        }

        ProductType? productType = _productTypeRepository.GetById(productTypeId);
        if (productType is null)
        {
            error = "Выбранный тип изделия не найден.";
            return false;
        }

        Material? material = _materialRepository.GetById(materialId);
        if (material is null)
        {
            error = "Выбранный материал не найден.";
            return false;
        }

        if (_clientRepository.GetById(clientId) is null)
        {
            error = "Выбранный клиент не найден.";
            return false;
        }

        try
        {
            decimal totalPrice = Order.CalculateTotalPrice(weightGrams, material.UnitPrice, productType.BaseWorkPrice);
            order = new Order(orderId, clientId, productTypeId, materialId, orderDate, weightGrams, totalPrice, status);
            return true;
        }
        catch (ArgumentException ex)
        {
            error = $"Ошибка валидации: {ex.Message}";
            return false;
        }
    }

    private void LoadLookupsIntoForm()
    {
        _formView.Clients = _clientRepository.ReadAll();
        _formView.ProductTypes = _productTypeRepository.GetAll();
        _formView.Materials = _materialRepository.GetAll();
    }

    private void RefreshList(string sort)
    {
        List<Order> orders = _orderRepository.GetAll(sort);
        _listView.Orders = orders;
        _listView.TotalRevenue = orders.Sum(o => o.TotalPrice);
    }
}
