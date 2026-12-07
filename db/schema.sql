CREATE DATABASE BikeStore;
GO

USE BikeStore;
GO

CREATE TABLE dbo.Role (
    RoleId INT NOT NULL,
    Title NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_Role PRIMARY KEY (RoleId),
    CONSTRAINT UQ_Role_Title UNIQUE (Title)
);

CREATE TABLE dbo.Unit (
    UnitId INT NOT NULL,
    Title NVARCHAR(20) NOT NULL,
    CONSTRAINT PK_Unit PRIMARY KEY (UnitId),
    CONSTRAINT UQ_Unit_Title UNIQUE (Title)
);

CREATE TABLE dbo.Category (
    CategoryId INT NOT NULL,
    Title NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_Category PRIMARY KEY (CategoryId),
    CONSTRAINT UQ_Category_Title UNIQUE (Title)
);

CREATE TABLE dbo.Supplier (
    SupplierId INT NOT NULL,
    Title NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_Supplier PRIMARY KEY (SupplierId),
    CONSTRAINT UQ_Supplier_Title UNIQUE (Title)
);

CREATE TABLE dbo.Manufacturer (
    ManufacturerId INT NOT NULL,
    Title NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_Manufacturer PRIMARY KEY (ManufacturerId),
    CONSTRAINT UQ_Manufacturer_Title UNIQUE (Title)
);

CREATE TABLE dbo.OrderStatus (
    OrderStatusId INT NOT NULL,
    Title NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_OrderStatus PRIMARY KEY (OrderStatusId),
    CONSTRAINT UQ_OrderStatus_Title UNIQUE (Title)
);

CREATE TABLE dbo.PickupPoint (
    PickupPointId INT NOT NULL,
    Address NVARCHAR(200) NOT NULL,
    CONSTRAINT PK_PickupPoint PRIMARY KEY (PickupPointId)
);
GO

CREATE TABLE dbo.[User] (
    UserId INT NOT NULL,
    RoleId INT NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    Login NVARCHAR(100) NOT NULL,
    Password NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_User PRIMARY KEY (UserId),
    CONSTRAINT UQ_User_Login UNIQUE (Login),
    CONSTRAINT FK_User_Role FOREIGN KEY (RoleId) REFERENCES dbo.Role (RoleId)
);
GO

CREATE TABLE dbo.Product (
    ProductId INT NOT NULL,
    Article NVARCHAR(10) NOT NULL,
    Title NVARCHAR(255) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    CategoryId INT NOT NULL,
    SupplierId INT NOT NULL,
    ManufacturerId INT NOT NULL,
    UnitId INT NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Discount INT NOT NULL CONSTRAINT DF_Product_Discount DEFAULT (0),
    StockQuantity INT NOT NULL CONSTRAINT DF_Product_Stock DEFAULT (0),
    PhotoPath NVARCHAR(260) NULL,
    CONSTRAINT PK_Product PRIMARY KEY (ProductId),
    CONSTRAINT UQ_Product_Article UNIQUE (Article),
    CONSTRAINT FK_Product_Category FOREIGN KEY (CategoryId) REFERENCES dbo.Category (CategoryId),
    CONSTRAINT FK_Product_Supplier FOREIGN KEY (SupplierId) REFERENCES dbo.Supplier (SupplierId),
    CONSTRAINT FK_Product_Manufacturer FOREIGN KEY (ManufacturerId) REFERENCES dbo.Manufacturer (ManufacturerId),
    CONSTRAINT FK_Product_Unit FOREIGN KEY (UnitId) REFERENCES dbo.Unit (UnitId),
    CONSTRAINT CK_Product_Price CHECK (Price >= 0),
    CONSTRAINT CK_Product_Discount CHECK (Discount >= 0 AND Discount <= 100),
    CONSTRAINT CK_Product_Stock CHECK (StockQuantity >= 0)
);
GO

CREATE TABLE dbo.[Order] (
    OrderId INT NOT NULL,
    OrderDate DATE NOT NULL,
    DeliveryDate DATE NULL,
    PickupPointId INT NOT NULL,
    UserId INT NULL,
    ReceiveCode INT NOT NULL,
    OrderStatusId INT NOT NULL,
    CONSTRAINT PK_Order PRIMARY KEY (OrderId),
    CONSTRAINT FK_Order_PickupPoint FOREIGN KEY (PickupPointId) REFERENCES dbo.PickupPoint (PickupPointId),
    CONSTRAINT FK_Order_User FOREIGN KEY (UserId) REFERENCES dbo.[User] (UserId),
    CONSTRAINT FK_Order_Status FOREIGN KEY (OrderStatusId) REFERENCES dbo.OrderStatus (OrderStatusId),
    CONSTRAINT CK_Order_Dates CHECK (DeliveryDate IS NULL OR DeliveryDate >= OrderDate)
);

CREATE TABLE dbo.OrderProduct (
    OrderId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL,
    CONSTRAINT PK_OrderProduct PRIMARY KEY (OrderId, ProductId),
    CONSTRAINT FK_OrderProduct_Order FOREIGN KEY (OrderId) REFERENCES dbo.[Order] (OrderId) ON DELETE CASCADE,
    CONSTRAINT FK_OrderProduct_Product FOREIGN KEY (ProductId) REFERENCES dbo.Product (ProductId),
    CONSTRAINT CK_OrderProduct_Qty CHECK (Quantity > 0)
);
GO

INSERT INTO dbo.Role (RoleId, Title) VALUES (1, N'Администратор');
INSERT INTO dbo.Role (RoleId, Title) VALUES (2, N'Менеджер');
INSERT INTO dbo.Role (RoleId, Title) VALUES (3, N'Авторизированный клиент');
GO

INSERT INTO dbo.Unit (UnitId, Title) VALUES (1, N'шт.');
GO

INSERT INTO dbo.Category (CategoryId, Title) VALUES (1, N'Велосипед взрослый горный');
INSERT INTO dbo.Category (CategoryId, Title) VALUES (2, N'Велосипед городской подростковый');
INSERT INTO dbo.Category (CategoryId, Title) VALUES (3, N'Велосипед городской взрослый');
INSERT INTO dbo.Category (CategoryId, Title) VALUES (4, N'Велосипед детский горный');
INSERT INTO dbo.Category (CategoryId, Title) VALUES (5, N'Велосипед детский городской');
GO

INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (1, N'ВелоСтрана');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (2, N'ЯндексМаркет');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (3, N'Скилс');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (4, N'ПерспективаГрупп');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (5, N'kari');
GO

INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (1, N'Slash');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (2, N'Shimano');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (3, N'Skill bike');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (4, N'NEXT');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (5, N'Aero');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (6, N'Fizard');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (7, N'kari');
GO

INSERT INTO dbo.OrderStatus (OrderStatusId, Title) VALUES (1, N'Новый');
INSERT INTO dbo.OrderStatus (OrderStatusId, Title) VALUES (2, N'Завершен');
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

INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (1, 1, N'Никифорова Весения Николаевна', N'94d5ous@gmail.com', N'uzWC67');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (2, 1, N'Сазонов Руслан Германович', N'uth4iz@mail.com', N'2L6KZG');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (3, 1, N'Одинцов Серафим Артёмович', N'5d4zbu@tutanota.com', N'rwVDh9');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (4, 2, N'Ситдикова Елена Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (5, 2, N'Ворсин Петр Евгеньевич', N'1qz4kw@mail.com', N'gynQMT');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (6, 2, N'Старикова Елена Павловна', N'4np6se@mail.com', N'AtnDjr');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (7, 3, N'Никифорова Анна Семеновна', N'yzls62@outlook.com', N'JlFRCZ');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (8, 3, N'Стелина Евгения Петровна', N'1diph5e@tutanota.com', N'8ntwUp');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (9, 3, N'Михайлюк Анна Вячеславовна', N'tjde7c@yahoo.com', N'YOyhfR');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (10, 3, N'Степанов Михаил Артёмович', N'wpmrc3do@tutanota.com', N'RSbvHv');
GO

INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (1, N'А112Т4', N'Велосипед взрослый горный Slash Stream 27.5 колеса (2025) 17" Черный (162-172 см)', N'Горный велосипед Slash Stream 27.5 (2025) – легкий и надежный компаньон для поездок по пересеченной местности. Мощные шатуны интенсивно передают усилия мышц на вал каретки.', 1, 1, 1, 1, 19775.00, 30, 15, N'Products\1.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (2, N'G843H5', N'Велосипед взрослый горный Slash Stream 27.5 колеса (2025) 19" Синий (172-182 см)', N'В комплектацию включены дисковые механические тормоза RPT DSC-310. Особый упор разработчики рамы данной модели сделали на увеличение прочности мест наибольшей нагрузки.', 1, 1, 1, 1, 19791.00, 30, 9, N'Products\2.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (3, N'D325D4', N'Велосипед городской подростковый серый', N'Городской подростковый велосипед - идеальный выбор для активного образа жизни! Откройте для себя комфорт и свободу передвижения с нашим стильным городским велосипедом.', 2, 2, 2, 1, 9919.00, 5, 12, N'Products\3.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (4, N'S432T5', N'Велосипед Skill Bike 3051, городской, 21 скорость, сталь, 29" колеса, черно-красный', N'SKILL BIKE модель 3051 - горный велосипед на спицах, обеспечивающий уверенную и комфортную езду как по городским улицам, так и по горной местности.', 3, 3, 3, 1, 16442.00, 15, 15, N'Products\4.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (5, N'F325D4', N'Велосипед Skillbike 3052, горный, складной, рама 17 дюймов, колеса 26 дюймов, 21 скорость', N'SKILL BIKE модель 3052 - велосипед складной, предназначен для тех, кто ценит комфорт, стиль и максимальную мобильность. Горный велосипед легко помещается в багажник и идеально подходит для активных поездок в городской суете.', 1, 3, 3, 1, 17985.00, 18, 50, N'Products\5.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (6, N'G432G6', N'Велосипед Skill Bike 3053, горный, двухподвесный, рама 17 дюймов, колеса 26 дюймов, 21 скорость', N'SKILL BIKE модель 3053 - горный велосипед на литых дисках, имеет амортизаторы как на переднем, так и на заднем колесе.', 1, 3, 3, 1, 17621.00, 20, 0, N'Products\6.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (7, N'H542F5', N'Велосипед MILANO M300, горный, для взрослых, 26", 7 скоростей', N'Горный велосипед MILANO M300 с диаметром колес 26 дюйма подойдет для подростков и взрослых, без усилий позволит преодолевать любые непроходимые каменистые поверхности и зоны бездорожья.', 1, 4, 4, 1, 13509.00, 4, 5, N'Products\7.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (8, N'C346F5', N'Горный велосипед скоростной, колёса 24", рама - 14", черно-красный', N'Горный велосипед – это надежный и стильный выбор для любителей активного отдыха. Удобное седло из искусственной кожи и наличие подножки добавляют удобства во время поездок.', 4, 4, 5, 1, 15212.00, 5, 4, N'Products\8.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (9, N'F256G6', N'26" Велосипед Fizard, 15" алюминий, дисковые тормоза, 21 скорость, серый', N'Горный велосипед Fizard — надёжный универсальный маунтинбайк для города и бездорожья.', 4, 4, 6, 1, 15126.00, 25, 3, N'Products\9.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (10, N'J532V5', N'Велосипед двухколесный детский 14 дюймов, со светящимися колесами, черный', N'Велосипед двухколесный детский 14 дюймов от Kari - это надежный и безопасный транспорт для вашего ребенка.', 5, 5, 7, 1, 6417.00, 8, 6, NULL);
GO

INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (1, '2023-02-27', '2023-04-20', 1, 10, 901, 1);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (2, '2022-09-28', '2023-04-21', 11, 1, 902, 1);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (3, '2023-03-21', '2023-04-22', 2, 2, 903, 1);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (4, '2023-02-20', '2023-04-23', 11, 3, 904, 2);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (5, '2023-03-17', '2023-04-24', 2, 10, 905, 2);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (6, '2023-03-01', '2023-04-25', 15, 1, 906, 2);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (7, '2023-02-28', '2023-04-26', 3, 2, 907, 2);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (8, '2023-03-31', '2023-04-27', 19, 3, 908, 1);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (9, '2023-04-02', '2023-04-28', 5, 10, 909, 1);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (10, '2023-04-03', '2023-04-29', 19, 10, 910, 1);
GO

INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (1, 1, 2);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (1, 2, 2);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (2, 2, 1);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (2, 1, 1);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (3, 3, 10);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (3, 4, 10);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (4, 5, 5);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (4, 3, 4);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (5, 6, 20);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (5, 7, 20);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (6, 1, 2);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (6, 2, 2);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (7, 8, 3);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (7, 9, 3);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (8, 5, 1);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (8, 6, 1);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (9, 10, 5);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (9, 9, 1);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (10, 9, 5);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (10, 10, 5);
GO
