# MiniCRM - Простая CRM система для малого бизнеса

![.NET](https://img.shields.io/badge/.NET-6.0-blue)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-6.0-green)
![Entity Framework](https://img.shields.io/badge/Entity_Framework_Core-6.0-red)
![SQL Server](https://img.shields.io/badge/SQL_Server-2019+-blue)

Минималистичная CRM-система, разработанная на ASP.NET Core Web API с использованием Entity Framework Core и SQL Server. Система предоставляет REST API для управления клиентами, товарами и заказами.

## Возможности

- **Управление клиентами**: CRUD операции для клиентов
- **Управление товарами**: CRUD операции для товарного каталога
- **Управление заказами**: Создание и управление заказами
- **Автоматическое управление запасами**: Учет остатков товаров на складе
- **RESTful API**: Полностью REST-совместимый API

## Технологический стек

- **Backend**: ASP.NET Core 6.0 Web API
- **ORM**: Entity Framework Core 6.0
- **Database**: Microsoft SQL Server
- **Authentication**: (пока не реализовано)
- **Documentation**: Swagger/OpenAPI

## Установка и запуск

### Предварительные требования

- [.NET 6.0 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (или LocalDB)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) или [Visual Studio Code](https://code.visualstudio.com/)

### Шаги установки

1. **Клонирование репозитория**
   ```bash
   git clone <repository-url>
   cd MiniCRM
   ```
2. **Настройка базы данных**
   - Убедитесь, что SQL Server запущен
   - Измените строку подключения в `appsettings.json` при необходимости:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MiniCRM;Trusted_Connection=true;MultipleActiveResultSets=true"
   }
   ```

3. **Применение миграций**
   ```bash
   dotnet ef database update
   ```
   Или через Package Manager Console в Visual Studio:
   ```powershell
   Update-Database
   ```

4. **Запуск приложения**
   ```bash
   dotnet run
   ```
   Или через Visual Studio: F5

5. **Открытие Swagger UI**
   - Перейдите по адресу: `https://localhost:7000/swagger` (или другому порту)
   - Для разработки: `http://localhost:5000/swagger`

## API Endpoints

### Клиенты (`/api/customers`)

| Метод | Endpoint | Описание |
|-------|----------|----------|
| GET | `/api/customers` | Получить всех клиентов |
| GET | `/api/customers/{id}` | Получить клиента по ID |
| POST | `/api/customers` | Создать нового клиента |
| PUT | `/api/customers/{id}` | Обновить клиента |
| DELETE | `/api/customers/{id}` | Удалить клиента |

### Товары (`/api/products`)

| Метод | Endpoint | Описание |
|-------|----------|----------|
| GET | `/api/products` | Получить все товары |
| GET | `/api/products/{id}` | Получить товар по ID |
| POST | `/api/products` | Создать новый товар |
| PUT | `/api/products/{id}` | Обновить товар |
| DELETE | `/api/products/{id}` | Удалить товар |

### Заказы (`/api/orders`)

| Метод | Endpoint | Описание |
|-------|----------|----------|
| GET | `/api/orders` | Получить все заказы |
| GET | `/api/orders/{id}` | Получить заказ по ID |
| POST | `/api/orders` | Создать новый заказ |
| PUT | `/api/orders/{id}/status` | Обновить статус заказа |
| DELETE | `/api/orders/{id}` | Удалить заказ |

## Примеры использования

### Создание клиента

**Request:**
```bash
POST /api/customers
Content-Type: application/json

{
  "firstName": "Иван",
  "lastName": "Петров",
  "email": "ivan.petrov@email.com",
  "phone": "+7 (999) 123-45-67",
  "address": "ул. Примерная, д. 123"
}
```

**Response:**
```json
{
  "id": 1,
  "firstName": "Иван",
  "lastName": "Петров",
  "email": "ivan.petrov@email.com",
  "phone": "+7 (999) 123-45-67",
  "address": "ул. Примерная, д. 123",
  "createdDate": "2024-01-15T10:30:00Z"
}
```

### Создание заказа

**Request:**
```bash
POST /api/orders
Content-Type: application/json

{
  "customerId": 1,
  "orderItems": [
    {
      "productId": 1,
      "quantity": 2
    },
    {
      "productId": 2,
      "quantity": 1
    }
  ]
}
```

## 🗄 Структура базы данных

### Таблицы:
- **Customers**: Информация о клиентах
- **Products**: Каталог товаров
- **Orders**: Заказы клиентов
- **OrderItems**: Позиции в заказах

### Отношения:
- Один клиент → Много заказов
- Один заказ → Много позиций заказа
- Один товар → Много позиций в заказах

## Миграции

### Создание новой миграции:
```bash
dotnet ef migrations add <MigrationName>
```

### Применение миграций:
```bash
dotnet ef database update
```

### Откат миграции:
```bash
dotnet ef database update <PreviousMigrationName>
```

## Тестирование

Для тестирования API можно использовать:

1. **Swagger UI**: Доступно по `/swagger`
2. **Postman**: Импортируйте коллекцию из `docs/` папки
3. **curl**: Примеры команд в документации

   
