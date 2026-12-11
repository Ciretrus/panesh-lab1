using System.Collections.Specialized;
using System.Globalization;
using JewelryWorkshop.Models;
using JewelryWorkshop.Repositories;
using JewelryWorkshop.Views;

namespace JewelryWorkshop.Controllers;

/// <summary>
/// Контроллер MVC для управления справочником материалов (ЛР4).
/// </summary>
public class MaterialController
{
    private readonly Material_rep_DB _repository;
    private readonly MaterialListView _listView;
    private readonly MaterialFormView _formView;

    public MaterialController(Material_rep_DB repository, MaterialListView listView, MaterialFormView formView)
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
        _listView.Materials = _repository.GetAll();
        return _listView.RenderHtml();
    }

    public string HandleGetAdd()
    {
        _formView.Title = "Добавление материала";
        _formView.FormAction = "/materials/add";
        _formView.SubmitButtonText = "Добавить материал";
        _formView.MaterialId = null;
        _formView.Name = string.Empty;
        _formView.UnitPrice = string.Empty;
        _formView.ErrorMessage = null;
        return _formView.RenderHtml();
    }

    public string HandlePostAdd(NameValueCollection formData)
    {
        ArgumentNullException.ThrowIfNull(formData);

        string name = formData["name"]?.Trim() ?? string.Empty;
        string priceRaw = formData["unitPrice"]?.Trim().Replace(',', '.') ?? string.Empty;

        _formView.Title = "Добавление материала";
        _formView.FormAction = "/materials/add";
        _formView.SubmitButtonText = "Добавить материал";
        _formView.MaterialId = null;
        _formView.Name = name;
        _formView.UnitPrice = priceRaw;

        if (!decimal.TryParse(priceRaw, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal unitPrice))
        {
            _formView.ErrorMessage = "Стоимость материала должна быть корректным числом.";
            return _formView.RenderHtml();
        }

        try
        {
            var material = new Material(1, name, unitPrice);
            _repository.Add(material);

            _listView.StatusMessage = $"Материал «{material.Name}» успешно добавлен.";
            _listView.ErrorMessage = null;
            _listView.Materials = _repository.GetAll();
            return _listView.RenderHtml();
        }
        catch (ArgumentException ex)
        {
            _formView.ErrorMessage = $"Ошибка валидации: {ex.Message}";
            return _formView.RenderHtml();
        }
        catch (Exception ex)
        {
            _formView.ErrorMessage = $"Ошибка сохранения (возможно, материал с таким названием уже существует): {ex.Message}";
            return _formView.RenderHtml();
        }
    }

    public string HandleGetEdit(NameValueCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (!int.TryParse(query["id"], out int id))
        {
            _listView.ErrorMessage = "Некорректный ID материала.";
            _listView.StatusMessage = null;
            _listView.Materials = _repository.GetAll();
            return _listView.RenderHtml();
        }

        Material? material = _repository.GetById(id);
        if (material is null)
        {
            _listView.ErrorMessage = $"Материал #{id} не найден.";
            _listView.StatusMessage = null;
            _listView.Materials = _repository.GetAll();
            return _listView.RenderHtml();
        }

        _formView.Title = $"Редактирование материала #{material.Id}";
        _formView.FormAction = "/materials/edit";
        _formView.SubmitButtonText = "Сохранить изменения";
        _formView.MaterialId = material.Id;
        _formView.Name = material.Name;
        _formView.UnitPrice = material.UnitPrice.ToString("F2", CultureInfo.InvariantCulture);
        _formView.ErrorMessage = null;
        return _formView.RenderHtml();
    }

    public string HandlePostEdit(NameValueCollection formData)
    {
        ArgumentNullException.ThrowIfNull(formData);

        if (!int.TryParse(formData["id"], out int id) || id <= 0)
        {
            _listView.ErrorMessage = "Некорректный ID материала.";
            _listView.StatusMessage = null;
            _listView.Materials = _repository.GetAll();
            return _listView.RenderHtml();
        }

        string name = formData["name"]?.Trim() ?? string.Empty;
        string priceRaw = formData["unitPrice"]?.Trim().Replace(',', '.') ?? string.Empty;

        _formView.Title = $"Редактирование материала #{id}";
        _formView.FormAction = "/materials/edit";
        _formView.SubmitButtonText = "Сохранить изменения";
        _formView.MaterialId = id;
        _formView.Name = name;
        _formView.UnitPrice = priceRaw;

        if (!decimal.TryParse(priceRaw, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal unitPrice))
        {
            _formView.ErrorMessage = "Стоимость материала должна быть корректным числом.";
            return _formView.RenderHtml();
        }

        try
        {
            var updated = new Material(id, name, unitPrice);
            bool replaced = _repository.ReplaceById(id, updated);
            _listView.StatusMessage = replaced ? $"Материал #{id} успешно обновлён." : null;
            _listView.ErrorMessage = replaced ? null : $"Материал #{id} не найден.";
            _listView.Materials = _repository.GetAll();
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
                    _listView.StatusMessage = $"Материал #{id} успешно удалён.";
                }
                else
                {
                    _listView.ErrorMessage = $"Материал #{id} не найден.";
                }
            }
            catch (Exception)
            {
                _listView.ErrorMessage = $"Невозможно удалить материал #{id}: он используется в существующих заказах.";
            }
        }
        else
        {
            _listView.ErrorMessage = "Некорректный ID материала.";
        }

        _listView.Materials = _repository.GetAll();
        return _listView.RenderHtml();
    }
}
