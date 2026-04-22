# 🛒 ShopAdmin — Практическая работа №6

**Дисциплина:** Программирование корпоративных систем  
**Преподаватель:** Яковлев Михаил Сергеевич  
**Семестр:** 2, 2025–2026

---

## Стек технологий

| Слой | Технология |
|------|-----------|
| Backend API | ASP.NET Core 8, C# |
| База данных | SQLite + Entity Framework Core 8 |
| Frontend | Blazor WebAssembly 8 |
| Документация API | Swagger / OpenAPI |

---

## Структура проекта

```
ShopApp/
├── BlazorServer/               ← ASP.NET Core API (порт 7200)
│   ├── Controllers/
│   │   └── ProductsController.cs   ← CRUD + фильтрация + статистика
│   ├── Data/
│   │   └── AppDbContext.cs          ← EF Core контекст + seed данные
│   ├── Models/
│   │   └── Product.cs               ← Модель с валидацией
│   └── Program.cs                   ← Конфигурация приложения
│
└── BlazorClient/               ← Blazor WebAssembly (порт 7100)
    ├── Pages/
    │   └── Index.razor             ← Главная страница (список товаров)
    ├── Shared/
    │   ├── MainLayout.razor        ← Шапка + переключатель темы
    │   ├── ProductForm.razor       ← Форма добавления/редактирования
    │   ├── ConfirmDialog.razor     ← Диалог подтверждения удаления
    │   └── Toast.razor             ← Уведомления
    ├── Services/
    │   ├── ProductService.cs       ← HTTP-клиент для API
    │   └── ThemeService.cs         ← Управление темой
    └── wwwroot/css/app.css         ← Стили (светлая/тёмная тема)
```

---

## ⚡ Как запустить (пошагово)

### Требования
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8) — проверить: `dotnet --version`

---

### Шаг 1 — Запустить API сервер (BlazorServer)

Открыть **первый** терминал:

```bash
cd ShopApp/BlazorServer
dotnet run
```

**Что произойдёт:**
- Создастся файл `shop.db` (SQLite база данных)
- Автоматически применятся seed-данные (5 тестовых товаров)
- Сервер запустится на `https://localhost:7200`
- Swagger UI откроется по адресу: `https://localhost:7200/swagger`

> ⚠️ **Важно:** оставить этот терминал открытым!

---

### Шаг 2 — Запустить клиент (BlazorClient)

Открыть **второй** терминал:

```bash
cd ShopApp/BlazorClient
dotnet run
```

Клиент запустится на `https://localhost:7100`

Открыть браузер и перейти: **https://localhost:7100**

> При первом запуске браузер может предупредить о сертификате.  
> Нажать «Дополнительно» → «Перейти на сайт».

---

### Быстрый запуск (оба проекта сразу, два терминала)

```bash
# Терминал 1
cd ShopApp/BlazorServer && dotnet run

# Терминал 2
cd ShopApp/BlazorClient && dotnet run
```

---

### Если порт занят

```bash
# Убить процессы на портах 7200 и 7100
# Windows:
netstat -ano | findstr :7200
taskkill /PID <номер_PID> /F

# Linux/Mac:
lsof -ti:7200 | xargs kill -9
lsof -ti:7100 | xargs kill -9
```

---

## API Endpoints

| Метод | URL | Описание |
|-------|-----|----------|
| `GET` | `/api/products` | Список всех товаров |
| `GET` | `/api/products?search=ноутбук` | Поиск по названию/описанию |
| `GET` | `/api/products?category=Смартфоны` | Фильтр по категории |
| `GET` | `/api/products?onlyActive=true` | Только активные |
| `GET` | `/api/products?sort=price&order=desc` | Сортировка |
| `GET` | `/api/products/{id}` | Товар по ID |
| `POST` | `/api/products` | Создать товар |
| `PUT` | `/api/products/{id}` | Обновить товар |
| `DELETE` | `/api/products/{id}` | Удалить товар |
| `GET` | `/api/products/categories` | Список категорий |
| `GET` | `/api/products/stats` | Статистика |

---

## 🔥 Тест-кейсы (для преподавателя)

### ✅ Позитивные тесты

**Создание товара — минимальные данные:**
```json
POST /api/products
{
  "name": "Тест товар",
  "price": 100,
  "quantity": 1,
  "description": "",
  "category": "",
  "isActive": true
}
→ 201 Created
```

**Создание товара — полные данные:**
```json
POST /api/products
{
  "name": "Новый смартфон XZ Pro",
  "description": "Флагман 2025 года, 256GB",
  "price": 89999.99,
  "quantity": 50,
  "category": "Смартфоны",
  "isActive": true
}
→ 201 Created
```

**Обновление цены и количества:**
```json
PUT /api/products/1
{
  "name": "Ноутбук Acer Aspire 5",
  "description": "Intel Core i5, 16GB RAM, 512GB SSD (обновлено)",
  "price": 52990,
  "quantity": 7,
  "category": "Ноутбуки",
  "isActive": true
}
→ 200 OK
```

**Деактивировать товар:**
```json
PUT /api/products/1
{
  ...,
  "isActive": false
}
→ 200 OK
```

**Удалить товар:**
```
DELETE /api/products/3
→ 200 OK { "message": "Товар 'Наушники Sony WH-1000XM5' успешно удалён", "id": 3 }
```

---

### ❌ Негативные тесты (кривые запросы)

**Пустое тело запроса:**
```
POST /api/products
(пустое тело)
→ 400 Bad Request { "message": "Тело запроса пустое" }
```

**Отрицательная цена:**
```json
POST /api/products
{ "name": "Тест", "price": -500, "quantity": 1 }
→ 400 Bad Request (ошибка валидации цены)
```

**Нулевая цена:**
```json
POST /api/products
{ "name": "Тест", "price": 0, "quantity": 1 }
→ 400 Bad Request
```

**Слишком длинное название (201 символ):**
```json
POST /api/products
{ "name": "ААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААААА", "price": 100, "quantity": 1 }
→ 400 Bad Request
```

**Слишком короткое название (1 символ):**
```json
POST /api/products
{ "name": "А", "price": 100, "quantity": 1 }
→ 400 Bad Request
```

**Дубликат названия:**
```json
POST /api/products
{ "name": "Ноутбук Acer Aspire 5", "price": 100, "quantity": 1 }
→ 409 Conflict { "message": "Товар с названием 'Ноутбук Acer Aspire 5' уже существует" }
```

**Несуществующий ID:**
```
GET /api/products/999999
→ 404 Not Found { "message": "Товар с ID=999999 не найден" }

DELETE /api/products/999999
→ 404 Not Found

PUT /api/products/999999 { ... }
→ 404 Not Found
```

**Отрицательный ID:**
```
GET /api/products/-1
→ 400 Bad Request { "message": "ID должен быть положительным числом" }

DELETE /api/products/-5
→ 400 Bad Request

PUT /api/products/0 { ... }
→ 400 Bad Request
```

**ID в URL ≠ ID в теле:**
```json
PUT /api/products/1
{ "id": 99, "name": "Тест", "price": 100, "quantity": 1 }
→ 400 Bad Request { "message": "ID в URL и теле запроса не совпадают" }
```

**Отрицательное количество:**
```json
POST /api/products
{ "name": "Тест2", "price": 100, "quantity": -10 }
→ 400 Bad Request
```

**Количество больше максимума:**
```json
POST /api/products
{ "name": "Тест3", "price": 100, "quantity": 200000 }
→ 400 Bad Request
```

**Слишком длинное описание (1001 символ):**
```json
POST /api/products
{ "name": "Тест4", "price": 100, "quantity": 1, "description": "<1001 символ>" }
→ 400 Bad Request
```

**Цена без дробной части (допустимо):**
```json
POST /api/products
{ "name": "Тест5", "price": 1, "quantity": 1 }
→ 201 Created  ← это валидный запрос
```

**Запрос без заголовка Content-Type:**
```
POST /api/products
Content-Type: text/plain
"это не json"
→ 415 Unsupported Media Type
```

---

## Функциональность интерфейса

- 📦 **Список товаров** в таблице с пагинацией по количеству
- 🔍 **Поиск** по названию, описанию, категории (Enter или автоматически)
- 🗂️ **Фильтр** по категории (выпадающий список)
- ✅ **Фильтр** «Только активные»
- ↕️ **Сортировка** по ID / Названию / Цене / Кол-ву / Дате
- ➕ **Добавление** товара через модальное окно с валидацией
- ✏️ **Редактирование** товара через модальное окно
- 🗑️ **Удаление** с диалогом подтверждения
- 📊 **Статистика** — карточки вверху (всего, активных, сумма склада, ср. цена)
- 🌙 **Тёмная/светлая тема** — кнопка в шапке
- 🔔 **Toast-уведомления** об успехе/ошибке операций

---

## Entity Framework Core

База данных создаётся автоматически при первом запуске.

Файл базы: `BlazorServer/shop.db`

**Модель Product:**

| Поле | Тип | Ограничения |
|------|-----|-------------|
| Id | int | PK, auto-increment |
| Name | string | Required, 2–200 символов |
| Description | string | Max 1000 символов |
| Price | decimal | 0.01 – 9 999 999 |
| Quantity | int | 0 – 100 000 |
| Category | string | Max 100 символов |
| CreatedAt | DateTime | Устанавливается автоматически |
| IsActive | bool | По умолчанию true |

---

## Возможные проблемы

| Проблема | Решение |
|----------|---------|
| `SSL certificate error` | `dotnet dev-certs https --trust` |
| `CORS error` в консоли браузера | Убедиться что BlazorServer запущен на порту 7200 |
| `shop.db locked` | Закрыть все подключения к БД, перезапустить сервер |
| Порт занят | Изменить порты в `appsettings.json` и `launchSettings.json` |
# ShoppApp
