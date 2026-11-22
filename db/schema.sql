CREATE DATABASE BuildStore;
GO

USE BuildStore;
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

INSERT INTO dbo.Category (CategoryId, Title) VALUES (1, N'Общестроительные материалы');
INSERT INTO dbo.Category (CategoryId, Title) VALUES (2, N'Стеновые и фасадные материалы');
INSERT INTO dbo.Category (CategoryId, Title) VALUES (3, N'Сухие строительные смеси и гидроизоляция');
INSERT INTO dbo.Category (CategoryId, Title) VALUES (4, N'Ручной инструмент');
INSERT INTO dbo.Category (CategoryId, Title) VALUES (5, N'Защита лица, глаз, головы');
GO

INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (1, N'М500');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (2, N'Изостронг');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (3, N'Knauf');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (4, N'MixMaster');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (5, N'ЛСР');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (6, N'ВОЛМА');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (7, N'Vinylon');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (8, N'Павловский завод');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (9, N'Weber');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (10, N'Hesler');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (11, N'Armero');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (12, N'Wenzo Roma');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (13, N'KILIMGRIN');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (14, N'Исток');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (15, N'RUIZ');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (16, N'Husqvarna');
INSERT INTO dbo.Supplier (SupplierId, Title) VALUES (17, N'Delta');
GO

INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (1, N'М500');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (2, N'Изостронг');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (3, N'Knauf');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (4, N'MixMaster');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (5, N'ЛСР');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (6, N'ВОЛМА');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (7, N'Vinylon');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (8, N'Павловский завод');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (9, N'Weber');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (10, N'Hesler');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (11, N'Armero');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (12, N'Wenzo Roma');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (13, N'KILIMGRIN');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (14, N'Исток');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (15, N'RUIZ');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (16, N'Husqvarna');
INSERT INTO dbo.Manufacturer (ManufacturerId, Title) VALUES (17, N'Delta');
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
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (4, 2, N'Степанов Михаил Артёмович', N'1diph5e@tutanota.com', N'8ntwUp');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (5, 2, N'Ворсин Петр Евгеньевич', N'tjde7c@yahoo.com', N'YOyhfR');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (6, 2, N'Старикова Елена Павловна', N'wpmrc3do@tutanota.com', N'RSbvHv');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (7, 3, N'Михайлюк Анна Вячеславовна', N'5d4zbu@tutanota.com', N'rwVDh9');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (8, 3, N'Ситдикова Елена Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (9, 3, N'Никифорова Весения Николаевна', N'1qz4kw@mail.com', N'gynQMT');
INSERT INTO dbo.[User] (UserId, RoleId, FullName, Login, Password) VALUES (10, 3, N'Сазонов Руслан Германович', N'4np6se@mail.com', N'AtnDjr');
GO

INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (1, N'PMEZMH', N'Цемент', N'Цемент Евроцемент М500 Д0 ЦЕМ I 42,5 50 кг', 1, 1, 1, 1, 440.00, 8, 34, N'Products\PMEZMH.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (2, N'BPV4MM', N'Пленка техническая', N'Пленка техническая полиэтиленовая Изостронг 60 мк 3 м рукав 1,5 м, пог.м', 1, 2, 2, 1, 8.00, 8, 2, N'Products\BPV4MM.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (3, N'JVL42J', N'Пленка техническая', N'Пленка техническая полиэтиленовая Изостронг 100 мк 3 м рукав 1,5 м, пог.м', 1, 2, 2, 1, 13.00, 4, 34, N'Products\JVL42J.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (4, N'F895RB', N'Песок строительный', N'Песок строительный 50 кг', 1, 3, 3, 1, 102.00, 6, 7, N'Products\F895RB.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (5, N'3XBOTN', N'Керамзит фракция', N'Керамзит фракция 10-20 мм 0,05 куб.м', 1, 4, 4, 1, 110.00, 5, 21, N'Products\3XBOTN.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (6, N'3L7RCZ', N'Газобетон', N'Газобетон ЛСР 100х250х625 мм D400', 2, 5, 5, 1, 7400.00, 2, 20, N'Products\3L7RCZ.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (7, N'S72AM3', N'Пазогребневая плита', N'Пазогребневая плита ВОЛМА Гидро 667х500х80 мм полнотелая', 2, 6, 6, 1, 500.00, 5, 35, N'Products\S72AM3.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (8, N'2G3280', N'Угол наружный', N'Угол наружный Vinylon 3050 мм серо-голубой', 2, 7, 7, 1, 795.00, 9, 20, N'Products\2G3280.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (9, N'MIO8YV', N'Кирпич', N'Кирпич рядовой Боровичи полнотелый М150 250х120х65 мм 1NF', 2, 6, 6, 1, 30.00, 9, 31, N'Products\MIO8YV.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (10, N'UER2QD', N'Скоба для пазогребневой плиты', N'Скоба для пазогребневой плиты Knauf С1 120х100 мм', 2, 3, 3, 1, 25.00, 8, 27, N'Products\UER2QD.jpg');
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (11, N'ZR70B4', N'Кирпич', N'Кирпич рядовой силикатный Павловский завод полнотелый М200 250х120х65 мм 1NF', 2, 8, 8, 1, 16.00, 3, 0, NULL);
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (12, N'LPDDM4', N'Штукатурка гипсовая', N'Штукатурка гипсовая Knauf Ротбанд 30 кг', 3, 3, 3, 1, 500.00, 6, 38, NULL);
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (13, N'LQ48MW', N'Штукатурка гипсовая', N'Штукатурка гипсовая Knauf МП-75 машинная 30 кг', 3, 9, 9, 1, 462.00, 6, 33, NULL);
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (14, N'O43COU', N'Шпаклевка', N'Шпаклевка полимерная Weber.vetonit LR + для сухих помещений белая 20 кг', 3, 6, 6, 1, 750.00, 1, 16, NULL);
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (15, N'M26EXW', N'Клей для плитки, керамогранита и камня', N'Клей для плитки, керамогранита и камня Крепс Усиленный серый (класс С1) 25 кг', 3, 3, 3, 1, 340.00, 8, 0, NULL);
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (16, N'K0YACK', N'Смесь цементно-песчаная', N'Смесь цементно-песчаная (ЦПС) 300 по ТУ MixMaster Универсал 25 кг', 3, 4, 4, 1, 160.00, 8, 19, NULL);
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (17, N'ASPXSG', N'Ровнитель', N'Ровнитель (наливной пол) финишный Weber.vetonit 4100 самовыравнивающийся высокопрочный 20 кг', 3, 9, 9, 1, 711.00, 10, 20, NULL);
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (18, N'ZKQ5FF', N'Лезвие для ножа', N'Лезвие для ножа Hesler 18 мм прямое (10 шт.)', 4, 10, 10, 1, 65.00, 6, 6, NULL);
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (19, N'4WZEOT', N'Лезвие для ножа', N'Лезвие для ножа Armero 18 мм прямое (10 шт.)', 4, 11, 11, 1, 110.00, 6, 17, NULL);
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (20, N'4JR1HN', N'Шпатель', N'Шпатель малярный 100 мм с пластиковой ручкой', 4, 10, 10, 1, 26.00, 6, 7, NULL);
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (21, N'Z3XFSP', N'Нож строительный', N'Нож строительный Hesler 18 мм с ломающимся лезвием пластиковый корпус', 4, 10, 10, 1, 63.00, 8, 5, NULL);
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (22, N'I6MH89', N'Валик', N'Валик Wenzo Roma полиакрил 250 мм ворс 18 мм для красок грунтов и антисептиков на водной основе с рукояткой', 4, 12, 12, 1, 326.00, 12, 3, NULL);
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (23, N'83M5ME', N'Кисть', N'Кисть плоская смешанная щетина 100х12 мм для красок и антисептиков на водной основе', 4, 11, 11, 1, 122.00, 9, 26, NULL);
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (24, N'61PGH3', N'Очки защитные', N'Очки защитные Delta Plus KILIMANDJARO (KILIMGRIN) открытые с прозрачными линзами', 5, 13, 13, 1, 184.00, 6, 25, NULL);
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (25, N'GN6ICZ', N'Каска защитная', N'Каска защитная Исток (КАС001О) оранжевая', 5, 14, 14, 1, 154.00, 15, 8, NULL);
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (26, N'Z3LO0U', N'Очки защитные', N'Очки защитные Delta Plus RUIZ (RUIZ1VI) закрытые с прозрачными линзами', 5, 15, 15, 1, 228.00, 9, 11, NULL);
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (27, N'QHNOKR', N'Маска защитная', N'Маска защитная Исток (ЩИТ001) ударопрочная и термостойкая', 5, 14, 14, 1, 251.00, 2, 22, NULL);
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (28, N'EQ6RKO', N'Подшлемник', N'Подшлемник для каски одноразовый', 5, 16, 16, 1, 36.00, 17, 22, NULL);
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (29, N'81F1WG', N'Каска защитная', N'Каска защитная Delta Plus BASEBALL DIAMOND V UP (DIAM5UPBCFLBS) белая', 5, 17, 17, 1, 1500.00, 2, 13, NULL);
INSERT INTO dbo.Product (ProductId, Article, Title, Description, CategoryId, SupplierId, ManufacturerId, UnitId, Price, Discount, StockQuantity, PhotoPath) VALUES
    (30, N'0YGHZ7', N'Очки защитные', N'Очки защитные Husqvarna Clear (5449638-01) открытые с прозрачными линзами', 5, 16, 16, 1, 700.00, 9, 36, NULL);
GO

INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (1, '2025-02-27', N'2025-04-20', 1, 7, 901, 1);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (2, '2024-09-28', N'2025-04-21', 11, 8, 902, 1);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (3, '2025-03-21', N'2025-04-22', 2, 9, 903, 1);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (4, '2025-02-20', N'2025-04-23', 11, 10, 904, 1);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (5, '2025-03-17', N'2025-04-24', 2, 7, 905, 1);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (6, '2025-03-01', N'2025-04-25', 15, 8, 906, 1);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (7, '2025-02-28', N'2025-04-26', 3, 9, 907, 1);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (8, '2025-03-31', N'2025-04-27', 19, 10, 908, 2);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (9, '2025-04-02', N'2025-04-28', 5, 9, 909, 2);
INSERT INTO dbo.[Order] (OrderId, OrderDate, DeliveryDate, PickupPointId, UserId, ReceiveCode, OrderStatusId) VALUES (10, '2025-04-03', N'2025-04-29', 19, 10, 910, 2);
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
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (6, 11, 1);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (6, 12, 1);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (7, 13, 10);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (7, 14, 10);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (8, 15, 5);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (8, 16, 4);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (9, 17, 5);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (9, 18, 1);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (10, 19, 5);
INSERT INTO dbo.OrderProduct (OrderId, ProductId, Quantity) VALUES (10, 20, 5);
GO
