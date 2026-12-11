# Схема базы данных CMDB

Логическая схема соответствует текущим моделям и связям Entity Framework Core.

```mermaid
erDiagram
    MANUFACTURERS ||--o{ DEVICE_MODELS : "производит"
    DEVICE_TYPES ||--o{ DEVICE_MODELS : "классифицирует"
    COMPANIES ||--o{ DEVICES : "владеет"
    DEVICE_TYPES ||--o{ DEVICES : "определяет тип"
    DEVICE_MODELS o|--o{ DEVICES : "описывает модель"
    DEVICE_STATUSES ||--o{ DEVICES : "определяет статус"
    OPERATING_SYSTEMS ||--o{ DEVICES : "установлена на"

    COMPANIES {
        int Id PK
        string Name
        string Address
        string PhoneNumber
        string Email
    }
    MANUFACTURERS {
        int Id PK
        string Name
    }
    DEVICE_TYPES {
        int Id PK
        string Name
    }
    DEVICE_MODELS {
        int Id PK
        int ManufacturerId FK
        int DeviceTypeId FK
        string Name
    }
    DEVICE_STATUSES {
        int Id PK
        string Name
    }
    OPERATING_SYSTEMS {
        int Id PK
        string Name
    }
    DEVICES {
        int Id PK
        int DeviceTypeId FK
        int DeviceModelId FK "необязательное"
        int OperatingSystemId FK
        int StatusId FK
        string Hostname
        string IPAddress
        string DomainName
        double Percent
    }
```

## Связи

| Связь | Тип | Обязательность |
|---|---|---|
| Компания → устройства | Один ко многим | У устройства должна быть компания |
| Производитель → модели | Один ко многим | У модели должен быть производитель |
| Тип устройства → модели | Один ко многим | У модели должен быть тип |
| Тип устройства → устройства | Один ко многим | У устройства должен быть тип |
| Модель → устройства | Один ко многим | Модель устройства может быть не указана |
| Статус → устройства | Один ко многим | У устройства должен быть статус |
| ОС → устройства | Один ко многим | У устройства должна быть ОС |

`DEVICES` соответствует классу `Device` и свойству `DbSet<Device> Devices`. Для всех связей в контексте задано поведение удаления `DeleteBehavior.Restrict`.

## Особенности текущей модели

- Тип хранится и у устройства, и у модели; внешние ключи не гарантируют их совпадение.
- Операционная система обязательна даже для устройств, у которых её может не быть.
- Это логическая схема: для создания таблиц примените миграцию EF Core.

## API и создание базы

Для справочников доступны маршруты `api/v1/companies`, `manufacturers`, `types`, `statuses`, `operating-systems`, `models` (все с префиксом `/api/v1/`). Каждый поддерживает GET списка, GET по `/{id}`, POST, PUT по `/{id}` и DELETE по `/{id}`. При удалении используемого справочника возвращается 409. Для устройства доступны GET/POST `/api/v1/devices`, GET/PUT/DELETE `/api/v1/devices/{id}`, а также прежний POST `/api/v1/create_device`. В PUT каждой сущности `id` в теле должен совпадать с ID в пути. POST и PUT принимают поля модели напрямую, без DTO; связанные записи задаются идентификаторами. Создание и обновление устройства требуют `companyId` и идентификаторы остальных обязательных справочников.

Связь `Company` → `Device` обязательна, удаление используемой компании запрещено. Создана начальная миграция EF Core. Для новой пустой базы укажите строку `ConnectionStrings:DefaultConnection` и выполните `dotnet ef database update`. Для существующей базы начальную миграцию нельзя применять без проверки схемы и истории миграций; обязательный `CompanyId` требует предварительного заполнения компаний и сопоставления устройств. Автоматического изменения существующих данных нет.
