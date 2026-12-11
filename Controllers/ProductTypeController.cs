using System.Collections.Specialized;
using System.Globalization;
using JewelryWorkshop.Models;
using JewelryWorkshop.Repositories;
using JewelryWorkshop.Views;

namespace JewelryWorkshop.Controllers;

/// <summary>
/// Контроллер MVC для управления справочником типов изделий (ЛР4).
/// </summary>
public class ProductTypeController
{
    private readonly ProductType_rep_DB _repository;
    private readonly ProductTypeListView _listView;
    private readonly ProductTypeFormView _formView;

    public ProductTypeController(ProductType_rep_DB repository, ProductTypeListView listView, ProductTypeFormView formView)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(listView);
        ArgumentNullException.ThrowIfNull(formView);

        _repository = repository;
        _listView = listView;
        _formView = formView;
    }

    public string HandleList()
    {
        _listView.StatusMessage = null;
        _listView.ErrorMessage = null;
        _listView.ProductTypes = _repository.GetAll();
        return _listView.RenderHtml();
    }

    public string HandleGetAdd()
    {
        _formView.Title = "Добавление типа изделия";
        _formView.FormAction = "/product-types/add";
        _formView.SubmitButtonText = "Добавить тип изделия";
        _formView.ProductTypeId = null;
        _formView.Name = string.Empty;
        _formView.BaseWorkPrice = string.Empty;
        _formView.ErrorMessage = null;
        return _formView.RenderHtml();
    }

    public string HandlePostAdd(NameValueCollection formData)
    {
        ArgumentNullException.ThrowIfNull(formData);

        string name = formData["name"]?.Trim() ?? string.Empty;
        string priceRaw = formData["baseWorkPrice"]?.Trim().Replace(',', '.') ?? string.Empty;

        _formView.Title = "Добавление типа изделия";
        _formView.FormAction = "/product-types/add";
        _formView.SubmitButtonText = "Добавить тип изделия";
        _formView.ProductTypeId = null;
        _formView.Name = name;
        _formView.BaseWorkPrice = priceRaw;

        if (!decimal.TryParse(priceRaw, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal baseWorkPrice))
        {
            _formView.ErrorMessage = "Базовая стоимость работы должна быть корректным числом.";
            return _formView.RenderHtml();
        }

        try
        {
            var productType = new ProductType(1, name, baseWorkPrice);
            _repository.Add(productType);

            _listView.StatusMessage = $"Тип изделия «{productType.Name}» успешно добавлен.";
            _listView.ErrorMessage = null;
            _listView.ProductTypes = _repository.GetAll();
            return _listView.RenderHtml();
        }
        catch (ArgumentException ex)
        {
            _formView.ErrorMessage = $"Ошибка валидации: {ex.Message}";
            return _formView.RenderHtml();
        }
        catch (Exception ex)
        {
            _formView.ErrorMessage = $"Ошибка сохранения (возможно, такой тип изделия уже существует): {ex.Message}";
            return _formView.RenderHtml();
        }
    }

    public string HandleGetEdit(NameValueCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (!int.TryParse(query["id"], out int id))
        {
            _listView.ErrorMessage = "Некорректный ID типа изделия.";
            _listView.StatusMessage = null;
            _listView.ProductTypes = _repository.GetAll();
            return _listView.RenderHtml();
        }

        ProductType? productType = _repository.GetById(id);
        if (productType is null)
        {
            _listView.ErrorMessage = $"Тип изделия #{id} не найден.";
            _listView.StatusMessage = null;
            _listView.ProductTypes = _repository.GetAll();
            return _listView.RenderHtml();
        }

        _formView.Title = $"Редактирование типа изделия #{productType.Id}";
        _formView.FormAction = "/product-types/edit";
        _formView.SubmitButtonText = "Сохранить изменения";
        _formView.ProductTypeId = productType.Id;
        _formView.Name = productType.Name;
        _formView.BaseWorkPrice = productType.BaseWorkPrice.ToString("F2", CultureInfo.InvariantCulture);
        _formView.ErrorMessage = null;
        return _formView.RenderHtml();
    }

    public string HandlePostEdit(NameValueCollection formData)
    {
        ArgumentNullException.ThrowIfNull(formData);

        if (!int.TryParse(formData["id"], out int id) || id <= 0)
        {
            _listView.ErrorMessage = "Некорректный ID типа изделия.";
            _listView.StatusMessage = null;
            _listView.ProductTypes = _repository.GetAll();
            return _listView.RenderHtml();
        }

        string name = formData["name"]?.Trim() ?? string.Empty;
        string priceRaw = formData["baseWorkPrice"]?.Trim().Replace(',', '.') ?? string.Empty;

        _formView.Title = $"Редактирование типа изделия #{id}";
        _formView.FormAction = "/product-types/edit";
        _formView.SubmitButtonText = "Сохранить изменения";
        _formView.ProductTypeId = id;
        _formView.Name = name;
        _formView.BaseWorkPrice = priceRaw;

        if (!decimal.TryParse(priceRaw, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal baseWorkPrice))
        {
            _formView.ErrorMessage = "Базовая стоимость работы должна быть корректным числом.";
            return _formView.RenderHtml();
        }

        try
        {
            var updated = new ProductType(id, name, baseWorkPrice);
            bool replaced = _repository.ReplaceById(id, updated);
            _listView.StatusMessage = replaced ? $"Тип изделия #{id} успешно обновлён." : null;
            _listView.ErrorMessage = replaced ? null : $"Тип изделия #{id} не найден.";
            _listView.ProductTypes = _repository.GetAll();
            return _listView.RenderHtml();
        }
        catch (ArgumentException ex)
        {
            _formView.ErrorMessage = $"Ошибка валидации: {ex.Message}";
            return _formView.RenderHtml();
        }
        catch (Exception ex)
        {
            _formView.ErrorMessage = $"Ошибка сохранения: {ex.Message}";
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
            try
            {
                bool deleted = _repository.DeleteById(id);
                if (deleted)
                {
                    _listView.StatusMessage = $"Тип изделия #{id} успешно удалён.";
                }
                else
                {
                    _listView.ErrorMessage = $"Тип изделия #{id} не найден.";
                }
            }
            catch (Exception)
            {
                _listView.ErrorMessage = $"Невозможно удалить тип изделия #{id}: он используется в существующих заказах.";
            }
        }
        else
        {
            _listView.ErrorMessage = "Некорректный ID типа изделия.";
        }

        _listView.ProductTypes = _repository.GetAll();
        return _listView.RenderHtml();
    }
}
