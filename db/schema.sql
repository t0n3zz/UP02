IF DB_ID('ToyStore') IS NULL
    CREATE DATABASE ToyStore;
GO

USE ToyStore;
GO

IF OBJECT_ID('dbo.OrderProduct','U')  IS NOT NULL DROP TABLE dbo.OrderProduct;
IF OBJECT_ID('dbo.[Order]','U')       IS NOT NULL DROP TABLE dbo.[Order];
IF OBJECT_ID('dbo.Product','U')       IS NOT NULL DROP TABLE dbo.Product;
IF OBJECT_ID('dbo.[User]','U')        IS NOT NULL DROP TABLE dbo.[User];
IF OBJECT_ID('dbo.OrderStatus','U')   IS NOT NULL DROP TABLE dbo.OrderStatus;
IF OBJECT_ID('dbo.PickupPoint','U')   IS NOT NULL DROP TABLE dbo.PickupPoint;
IF OBJECT_ID('dbo.Category','U')      IS NOT NULL DROP TABLE dbo.Category;
IF OBJECT_ID('dbo.Supplier','U')      IS NOT NULL DROP TABLE dbo.Supplier;
IF OBJECT_ID('dbo.Manufacturer','U')  IS NOT NULL DROP TABLE dbo.Manufacturer;
IF OBJECT_ID('dbo.Unit','U')          IS NOT NULL DROP TABLE dbo.Unit;
IF OBJECT_ID('dbo.Role','U')          IS NOT NULL DROP TABLE dbo.Role;
GO

CREATE TABLE dbo.Role (
    RoleId   INT           NOT NULL,
    Title    NVARCHAR(50)  NOT NULL,
    CONSTRAINT PK_Role       PRIMARY KEY (RoleId),
    CONSTRAINT UQ_Role_Title UNIQUE (Title)
);

CREATE TABLE dbo.Unit (
    UnitId   INT           NOT NULL,
    Title    NVARCHAR(20)  NOT NULL,
    CONSTRAINT PK_Unit       PRIMARY KEY (UnitId),
    CONSTRAINT UQ_Unit_Title UNIQUE (Title)
);

CREATE TABLE dbo.Category (
    CategoryId INT           NOT NULL,
    Title      NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_Category       PRIMARY KEY (CategoryId),
    CONSTRAINT UQ_Category_Title UNIQUE (Title)
);

CREATE TABLE dbo.Supplier (
    SupplierId INT           NOT NULL,
    Title      NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_Supplier       PRIMARY KEY (SupplierId),
    CONSTRAINT UQ_Supplier_Title UNIQUE (Title)
);

CREATE TABLE dbo.Manufacturer (
    ManufacturerId INT           NOT NULL,
    Title          NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_Manufacturer       PRIMARY KEY (ManufacturerId),
    CONSTRAINT UQ_Manufacturer_Title UNIQUE (Title)
);

CREATE TABLE dbo.PickupPoint (
    PickupPointId INT           NOT NULL,
    Address       NVARCHAR(200) NOT NULL,
    CONSTRAINT PK_PickupPoint PRIMARY KEY (PickupPointId)
);

CREATE TABLE dbo.OrderStatus (
    OrderStatusId INT          NOT NULL,
    Title         NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_OrderStatus       PRIMARY KEY (OrderStatusId),
    CONSTRAINT UQ_OrderStatus_Title UNIQUE (Title)
);
GO

CREATE TABLE dbo.[User] (
    UserId   INT           NOT NULL,
    RoleId   INT           NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    Login    NVARCHAR(100) NOT NULL,
    Password NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_User       PRIMARY KEY (UserId),
    CONSTRAINT UQ_User_Login UNIQUE (Login),
    CONSTRAINT FK_User_Role  FOREIGN KEY (RoleId) REFERENCES dbo.Role (RoleId)
);
GO

CREATE TABLE dbo.Product (
    ProductId      INT            NOT NULL,
    Article        NVARCHAR(10)   NOT NULL,
    Title          NVARCHAR(255)  NOT NULL,
    Description    NVARCHAR(MAX)  NULL,
    CategoryId     INT            NOT NULL,
    SupplierId     INT            NOT NULL,
    ManufacturerId INT            NOT NULL,
    UnitId         INT            NOT NULL,
    Price          DECIMAL(10,2)  NOT NULL,
    Discount       INT            NOT NULL CONSTRAINT DF_Product_Discount DEFAULT (0),
    StockQuantity  INT            NOT NULL CONSTRAINT DF_Product_Stock    DEFAULT (0),
    PhotoPath      NVARCHAR(260)  NULL,
    CONSTRAINT PK_Product              PRIMARY KEY (ProductId),
    CONSTRAINT UQ_Product_Article      UNIQUE (Article),
    CONSTRAINT FK_Product_Category     FOREIGN KEY (CategoryId)     REFERENCES dbo.Category (CategoryId),
    CONSTRAINT FK_Product_Supplier     FOREIGN KEY (SupplierId)     REFERENCES dbo.Supplier (SupplierId),
    CONSTRAINT FK_Product_Manufacturer FOREIGN KEY (ManufacturerId) REFERENCES dbo.Manufacturer (ManufacturerId),
    CONSTRAINT FK_Product_Unit         FOREIGN KEY (UnitId)         REFERENCES dbo.Unit (UnitId),
    CONSTRAINT CK_Product_Price        CHECK (Price >= 0),
    CONSTRAINT CK_Product_Discount     CHECK (Discount >= 0 AND Discount <= 100),
    CONSTRAINT CK_Product_Stock        CHECK (StockQuantity >= 0)
);
GO

CREATE TABLE dbo.[Order] (
    OrderId       INT  NOT NULL,
    OrderDate     DATE NOT NULL,
    DeliveryDate  DATE NULL,
    PickupPointId INT  NOT NULL,
    UserId        INT  NULL,
    ReceiveCode   INT  NOT NULL,
    OrderStatusId INT  NOT NULL,
    CONSTRAINT PK_Order             PRIMARY KEY (OrderId),
    CONSTRAINT FK_Order_PickupPoint FOREIGN KEY (PickupPointId) REFERENCES dbo.PickupPoint (PickupPointId),
    CONSTRAINT FK_Order_User        FOREIGN KEY (UserId)        REFERENCES dbo.[User] (UserId),
    CONSTRAINT FK_Order_Status      FOREIGN KEY (OrderStatusId) REFERENCES dbo.OrderStatus (OrderStatusId),
    CONSTRAINT CK_Order_Dates       CHECK (DeliveryDate IS NULL OR DeliveryDate >= OrderDate)
);

CREATE TABLE dbo.OrderProduct (
    OrderId   INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity  INT NOT NULL,
    CONSTRAINT PK_OrderProduct         PRIMARY KEY (OrderId, ProductId),
    CONSTRAINT FK_OrderProduct_Order   FOREIGN KEY (OrderId)   REFERENCES dbo.[Order] (OrderId) ON DELETE CASCADE,
    CONSTRAINT FK_OrderProduct_Product FOREIGN KEY (ProductId) REFERENCES dbo.Product (ProductId),
    CONSTRAINT CK_OrderProduct_Qty     CHECK (Quantity > 0)
);
GO

INSERT INTO dbo.Role (RoleId, Title) VALUES (1, N'Администратор');
INSERT INTO dbo.Role (RoleId, Title) VALUES (2, N'Менеджер');
INSERT INTO dbo.Role (RoleId, Title) VALUES (3, N'Авторизированный клиент');
GO

INSERT INTO dbo.Unit (UnitId, Title) VALUES (1, N'шт.');
GO

INSERT INTO dbo.Category (CategoryId, Title) VALUES (1, N'Игровой набор');
INSERT INTO dbo.Category (CategoryId, Title) VALUES (2, N'Конструктор');
INSERT INTO dbo.Category (CategoryId, Title) VALUES (3, N'Детский музыкальный инструмент');
INSERT INTO dbo.Category (CategoryId, Title) VALUES (4, N'Машинка');
GO

INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (1, N'Pikeshop');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (2, N'Playbig');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (3, N'Knauf');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (4, N'CHILITOY');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (5, N'Vinylon');
GO

INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (1, N'ABSпластик');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (2, N'BambiniFelici');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (3, N'Junion');
GO

INSERT INTO dbo.OrderStatus (OrderStatusId, Title) VALUES (1, N'Завершен');
INSERT INTO dbo.OrderStatus (OrderStatusId, Title) VALUES (2, N'Новый');
GO

INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (1, N'420151, г. Лесной, ул. Вишневая, 32');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (2, N'125061, г. Лесной, ул. Подгорная, 8');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (3, N'630370, г. Лесной, ул. Шоссейная, 24');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (4, N'400562, г. Лесной, ул. Зеленая, 32');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (5, N'614510, г. Лесной, ул. Маяковского, 47');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (6, N'410542, г. Лесной, ул. Светлая, 46');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (7, N'620839, г. Лесной, ул. Цветочная, 8');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (8, N'443890, г. Лесной, ул. Коммунистическая, 1');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (9, N'603379, г. Лесной, ул. Спортивная, 46');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (10, N'603721, г. Лесной, ул. Гоголя, 41');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (11, N'410172, г. Лесной, ул. Северная, 13');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (12, N'614611, г. Лесной, ул. Молодежная, 50');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (13, N'454311, г.Лесной, ул. Новая, 19');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (14, N'660007, г.Лесной, ул. Октябрьская, 19');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (15, N'603036, г. Лесной, ул. Садовая, 4');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (16, N'394060, г.Лесной, ул. Фрунзе, 43');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (17, N'410661, г. Лесной, ул. Школьная, 50');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (18, N'625590, г. Лесной, ул. Коммунистическая, 20');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (19, N'625683, г. Лесной, ул. 8 Марта');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (20, N'450983, г.Лесной, ул. Комсомольская, 26');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (21, N'394782, г. Лесной, ул. Чехова, 3');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (22, N'603002, г. Лесной, ул. Дзержинского, 28');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (23, N'450558, г. Лесной, ул. Набережная, 30');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (24, N'344288, г. Лесной, ул. Чехова, 1');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (25, N'614164, г.Лесной, ул. Степная, 30');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (26, N'394242, г. Лесной, ул. Коммунистическая, 43');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (27, N'660540, г. Лесной, ул. Солнечная, 25');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (28, N'125837, г. Лесной, ул. Шоссейная, 40');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (29, N'125703, г. Лесной, ул. Партизанская, 49');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (30, N'625283, г. Лесной, ул. Победы, 46');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (31, N'614753, г. Лесной, ул. Полевая, 35');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (32, N'426030, г. Лесной, ул. Маяковского, 44');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (33, N'450375, г. Лесной ул. Клубная, 44');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (34, N'625560, г. Лесной, ул. Некрасова, 12');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (35, N'630201, г. Лесной, ул. Комсомольская, 17');
INSERT INTO dbo.PickupPoint (PickupPointId, Address) VALUES (36, N'190949, г. Лесной, ул. Мичурина, 26');
GO

INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (1, 1, N'Ворсин Петр Евгеньевич', N'94d5ous@gmail.com', N'uzWC67');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (2, 1, N'Старикова Елена Павловна', N'uth4iz@mail.com', N'2L6KZG');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (3, 1, N'Одинцов Серафим Артёмович', N'yzls62@outlook.com', N'JlFRCZ');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (4, 2, N'Михайлюк Анна Вячеславовна', N'1diph5e@tutanota.com', N'8ntwUp');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (5, 2, N'Ситдикова Елена Анатольевна', N'tjde7c@yahoo.com', N'YOyhfR');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (6, 2, N'Никифорова Весения Николаевна', N'wpmrc3do@tutanota.com', N'RSbvHv');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (7, 3, N'Степанов Михаил Артёмович', N'5d4zbu@tutanota.com', N'rwVDh9');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (8, 3, N'Ворсин Петр Евгеньевич', N'ptec8ym@yahoo.com', N'LdNyos');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (9, 3, N'Старикова Елена Павловна', N'1qz4kw@mail.com', N'gynQMT');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (10, 3, N'Сазонов Руслан Германович', N'4np6se@mail.com', N'AtnDjr');
GO

INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (1, N'PMEZMH', N'Детский игровой набор машинок Щенячий патруль / Dogs mini . 9 героев + 9 инерфионных машинок', N'Детский набор машинок с героями мультсериала «Щенячий патруль» подойдет как для мальчиков, так и для девочек. В детский набор входит 9 фигурок щенков спасателей.', 1, 1, 1, 1, 1414.00, 22, 50, N'Products\1.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (2, N'BPV4MM', N'Конструктор Гарри Поттер Сова Букля 630 деталей совместим с lego harry potter, лего совместимый)', N'Коллекционная модель Букля состоит из множества потрясающих элементов, а также специального механизма внутри. С его помощью можно плавно поднимать-опускать крылья птицы.', 2, 2, 1, 1, 771.00, 15, 26, N'Products\2.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (3, N'JVL42J', N'Музыкальные инструменты для детей, ксилофон, барабаны, развивающие игрушки, игрушки для детей', N'Откройте мир музыки для вашего ребенка с этой уникальной игрушкой! Это многофункциональное музыкальное чудо объединяет в себе всё, что нужно для творческого развития.', 3, 2, 2, 1, 2750.00, 15, 0, N'Products\3.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (4, N'F895RB', N'Машинка игрушка диско шар светящаяся музыкальная', N'Светящаяся музыкальная машина с диско шаром переливается разными цветами, играет ритмичные мелодии, объезжает препятствия и крутится, поэтому с ней точно не будет скучно.', 4, 3, 1, 1, 368.00, 6, 7, N'Products\4.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (5, N'3XBOTN', N'Игровой набор Hot Wheels Action Loop Cyclone Challenge Track, с машинкой и удобным хранением, HTK16', N'Игровой набор Hot Wheels Action Loop Cyclone Challenge Track - это уникальная игра, которая позволит вам испытать себя и своих друзей в скорости и ловкости. Этот набор состоит из металлической дорожки с циклоном, которая создает потрясающий эффект и добавляет дополнительную сложность в игру.', 1, 3, 2, 1, 3426.00, 10, 21, N'Products\5.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (6, N'3L7RCZ', N'Игровой набор с деревянными машинками Стройплощадка Кран-Паркс, Junion', N'Игровой набор «Стройплощадка Кран-Паркс Junion» — это большая игрушечная парковка с деревянными машинками и настоящим подъёмным краном, придуманная в Яндексе настоящими родителями.', 1, 3, 3, 1, 7400.00, 15, 0, N'Products\6.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (7, N'S72AM3', N'Синтезатор детский с микрофоном 61 клавиша', N'Откройте для ребенка дверь в мир музыки с детским синтезатором! Этот компактный инструмент с микрофоном станет верным другом для юных музыкантов, помогая им развивать творческий потенциал и получать удовольствие от игры.', 3, 4, 3, 1, 1749.00, 10, 35, N'Products\7.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (8, N'2G3280', N'Деревянный игровой набор JUNION Стройплощадка "Кран-Паркс" с подъёмным, строительным краном и машинками, 18 предметов, подвижные элементы', N'Игровой набор «Стройплощадка Кран-Паркс Junion» — это большая игрушечная парковка с деревянными машинками и настоящим подъёмным краном, придуманная в Яндексе настоящими родителями.', 1, 5, 3, 1, 1624.00, 9, 20, N'Products\8.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (9, N'MIO8YV', N'Музыкальная игрушка интерактивная Пульт, детский прорезыватель для малышей', N'Музыкальная игрушка интерактивная Пульт, детский прорезыватель для малышей', 3, 5, 2, 1, 305.00, 9, 31, N'Products\9.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (10, N'UER2QD', N'Большой набор опытов и экспериментов для детей 14 в 1', N'Большой набор опытов и экспериментов для детей 14 в 1', 1, 5, 2, 1, 2506.00, 8, 27, N'Products\10.jpg');
GO

INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (1, '2025-02-27', '2025-04-20', 1, 7, 901, 1);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (2, '2024-09-28', '2025-04-21', 11, 8, 902, 1);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (3, '2025-03-21', '2025-04-22', 2, 9, 903, 1);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (4, '2025-02-20', '2025-04-23', 11, 10, 904, 1);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (5, '2025-03-17', '2025-04-24', 2, 7, 905, 1);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (6, '2025-03-01', '2025-04-25', 15, 8, 906, 1);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (7, '2025-02-28', '2025-04-26', 3, 9, 907, 1);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (8, '2025-03-31', '2025-04-27', 19, 10, 908, 2);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (9, '2025-04-02', '2025-04-28', 5, 9, 909, 2);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (10, '2025-04-03', '2025-04-29', 19, 10, 910, 2);
GO

INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (1, 1, 2);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (1, 2, 2);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (2, 3, 1);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (2, 4, 1);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (3, 5, 10);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (3, 6, 10);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (4, 7, 5);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (4, 8, 4);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (5, 9, 2);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (5, 10, 2);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (6, 1, 2);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (6, 2, 2);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (7, 3, 1);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (7, 4, 1);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (8, 5, 10);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (8, 6, 10);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (9, 7, 5);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (9, 8, 4);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (10, 9, 2);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (10, 10, 2);
GO
