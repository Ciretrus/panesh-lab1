# Шпаргалка по проекту «Ювелирная мастерская» (ЛР1 – ЛР4)

Краткое описание того, как устроено приложение, какие архитектурные решения и паттерны проектирования в нём использованы.

---

## 1. Общая архитектура: MVC без фреймворка

Приложение построено по архитектурному паттерну **MVC (Model – View – Controller)** поверх стандартного HTTP-сервера .NET (`System.Net.HttpListener`) без ASP.NET / ORM-фреймворков.

* **Model (Модель)** — `Models/` и `Repositories/`:
  * Сущности предметной области с полной инкапсуляцией и валидацией: `ClientBase`, `Client`, `ClientShort`, `Material`, `ProductType`, `Order`.
  * Репозитории для хранения и чтения данных (JSON, YAML, PostgreSQL через чистые SQL-запросы `Npgsql`).
* **View (Представление)** — `Views/`:
  * Классы окон (`MainWindowView`, `ClientDetailsView`, `ClientFormWindowView`, `MaterialListView`, `MaterialFormView`, `ProductTypeListView`, `ProductTypeFormView`, `OrderListView`, `OrderFormView`).
  * **Не содержат бизнес-логики** — только формируют HTML из переданных данных.
* **Controller (Контроллер)** — `Controllers/`:
  * `MainController`, `AddClientController`, `EditClientController`, `MaterialController`, `ProductTypeController`, `OrderController`.
  * Принимают запросы от `SimpleHttpServer`, валидируют ввод, вызывают репозитории, расчёт цены заказа (`Order.CalculateTotalPrice`) и передают данные в View.
* **Транспортный слой** — `Web/SimpleHttpServer.cs`:
  * Слушает `http://localhost:5000/` и маршрутизирует URL (`/`, `/materials`, `/product-types`, `/orders` и операции add/edit/delete/details) в нужный контроллер.

---

## 2. Как проходит запрос (жизненный цикл)

1. Браузер отправляет HTTP-запрос (например, `GET /?page=1` или `POST /orders/add`).
2. `SimpleHttpServer` разбирает путь и параметры (`QueryString` или тело `POST`-формы) и передаёт их в нужный контроллер.
3. Контроллер обращается к репозиторию (Модели), при необходимости валидирует данные через конструкторы сущностей.
4. Для клиентов репозиторий уведомляет подписанные View через паттерн **Наблюдатель**.
5. View возвращает готовую HTML-строку (`RenderHtml()`), а `SimpleHttpServer` отправляет её обратно в браузер.

---

## 3. Используемые паттерны проектирования (где и зачем)

| Паттерн | Где в коде | Зачем применён |
| :--- | :--- | :--- |
| **Наследование + Шаблонный метод** | `ClientBase` → `Client`, `ClientShort`; `Client_rep_base` → `Client_rep_json`, `Client_rep_yaml` | Вынесены общие поля, валидация и CRUD-логика работы со списком. Полностью убрано дублирование кода. |
| **Одиночка (Singleton)** | `Repositories/DatabaseConnection.cs` | Гарантирует единственную точку управления подключением к PostgreSQL (`GetInstance()`) и потокобезопасную инициализацию всех 4 таблиц. |
| **Делегация** | `Client_rep_DB`, `Material_rep_DB`, `ProductType_rep_DB`, `Order_rep_DB` → `DatabaseConnection` | Репозитории не наследуются от класса БД, а хранят ссылку на `_db` и делегируют ему выполнение SQL (`ExecuteQuery`, `ExecuteScalar`, `ExecuteNonQuery`). |
| **Адаптер (Object Adapter)** | `Repositories/Client_rep_DB_Adapter.cs` | Включает `Client_rep_DB` (Adaptee) в иерархию `Client_rep_base` (Target), чтобы контроллеры работали с БД, JSON и YAML одинаково. |
| **Наблюдатель (Observer)** | `IObservableRepository`, `IRepositoryObserver`, `Client_rep_base`, `MainWindowView`, `ClientDetailsView` | Репозиторий (Subject) уведомляет окна (Observers) при загрузке списка или полной карточки клиента (`NotifyListUpdated`, `NotifyClientDetailsLoaded`). |
| **Стратегия (в MVC)** | `ClientFormWindowView` + `AddClientController` / `EditClientController` | Один и тот же класс окна формы работает в двух разных режимах (пустая форма для добавления или заполненная для редактирования) за счёт разных контроллеров. |
| **Репозиторий (Repository)** | Все классы `*_rep_*` в `Repositories/` | Изолирует логику хранения данных (файлы / SQL) от контроллеров и моделей. |

---

## 4. База данных (PostgreSQL, 3НФ)

Схема описана в `database/schema.sql` и автоматически создаётся при старте в `DatabaseConnection`:
1. `clients` — клиенты (независимая сущность).
2. `materials` — справочник материалов (золото, серебро, платина, камни) и цена за единицу.
3. `product_types` — справочник типов изделий (кольца, серьги, браслеты, броши) и базовая стоимость работы.
4. `orders` — заказы, связанные внешними ключами (`ON DELETE RESTRICT`) с `clients`, `product_types` и `materials`.

**Формула цены заказа** (`Order.CalculateTotalPrice`):
$$\text{TotalPrice} = \text{WeightGrams} \times \text{Material.UnitPrice} + \text{ProductType.BaseWorkPrice}$$

---

## 5. Быстрый запуск

```bash
# Обычный запуск веб-приложения (http://localhost:5000/)
dotnet run

# Проверка сборки и всех 4 разделов без запуска сервера
dotnet run -- --verify
```
