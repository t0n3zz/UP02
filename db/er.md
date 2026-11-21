# ER-диаграмма БД ToyStore

Готовый файл для сдачи — **`ER_ToyStore.pdf`** в этой же папке.
Одна страница, 11 таблиц, атрибуты, первичные и внешние ключи, связи.

Ниже тот же состав в виде исходника Mermaid — на случай, если диаграмму
понадобится править или пересобрать.

```mermaid
erDiagram
    Role ||--o{ User : "имеет"
    User ||--o{ Order : "оформляет"
    PickupPoint ||--o{ Order : "пункт выдачи"
    OrderStatus ||--o{ Order : "статус"
    Order ||--|{ OrderProduct : "состоит из"
    Product ||--o{ OrderProduct : "входит в"
    Category ||--o{ Product : "категория"
    Supplier ||--o{ Product : "поставщик"
    Manufacturer ||--o{ Product : "производитель"
    Unit ||--o{ Product : "единица измерения"

    Role {
        int RoleId PK
        nvarchar Title UK
    }
    User {
        int UserId PK
        int RoleId FK
        nvarchar FullName
        nvarchar Login UK
        nvarchar Password
    }
    Category {
        int CategoryId PK
        nvarchar Title UK
    }
    Supplier {
        int SupplierId PK
        nvarchar Title UK
    }
    Manufacturer {
        int ManufacturerId PK
        nvarchar Title UK
    }
    Unit {
        int UnitId PK
        nvarchar Title UK
    }
    Product {
        int ProductId PK
        nvarchar Article UK
        nvarchar Title
        nvarchar Description
        int CategoryId FK
        int SupplierId FK
        int ManufacturerId FK
        int UnitId FK
        decimal Price
        int Discount
        int StockQuantity
        nvarchar PhotoPath
    }
    PickupPoint {
        int PickupPointId PK
        nvarchar Address
    }
    OrderStatus {
        int OrderStatusId PK
        nvarchar Title UK
    }
    Order {
        int OrderId PK
        date OrderDate
        date DeliveryDate
        int PickupPointId FK
        int UserId FK
        int ReceiveCode
        int OrderStatusId FK
    }
    OrderProduct {
        int OrderId PK_FK
        int ProductId PK_FK
        int Quantity
    }
```

## Если потребуется версия, снятая средствами СУБД

Задание допускает оба варианта — и редактор диаграмм, и выгрузку из СУБД.
Сданный PDF сделан редактором. Чтобы получить вариант из SSMS:

1. Выполнить `ToyStore.sql`, обновить список баз (F5).
2. `ToyStore` → `Database Diagrams` → ПКМ → `New Database Diagram`,
   согласиться на установку объектов поддержки диаграмм.
3. Добавить все 11 таблиц, разложить без пересечения связей.
4. ПКМ по пустому месту → `Show Relationship Labels`.
5. `File` → `Print Preview` → печать в `Microsoft Print to PDF`.
