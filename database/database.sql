IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211020630_InitialInventory'
)
BEGIN
    CREATE TABLE [Categories] (
        [CategoryId] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        [NormalizedName] nvarchar(100) NOT NULL,
        [Description] nvarchar(250) NULL,
        CONSTRAINT [PK_Categories] PRIMARY KEY ([CategoryId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211020630_InitialInventory'
)
BEGIN
    CREATE TABLE [Suppliers] (
        [SupplierId] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        [NormalizedName] nvarchar(100) NOT NULL,
        [Phone] nvarchar(30) NULL,
        [Email] nvarchar(150) NULL,
        [Address] nvarchar(250) NULL,
        CONSTRAINT [PK_Suppliers] PRIMARY KEY ([SupplierId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211020630_InitialInventory'
)
BEGIN
    CREATE TABLE [Products] (
        [ProductId] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        [Description] nvarchar(250) NOT NULL,
        [Price] decimal(19,8) NOT NULL,
        [CategoryId] int NOT NULL,
        [Stock] int NOT NULL,
        [MinimumStock] int NOT NULL,
        [IsActive] bit NOT NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Products] PRIMARY KEY ([ProductId]),
        CONSTRAINT [CK_Products_Price] CHECK ([Price] >= 0.01 AND [Price] <= 1000000),
        CONSTRAINT [CK_Products_Stock] CHECK ([Stock] >= 0 AND [MinimumStock] >= 0),
        CONSTRAINT [FK_Products_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([CategoryId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211020630_InitialInventory'
)
BEGIN
    CREATE TABLE [InventoryMovements] (
        [MovementId] int NOT NULL IDENTITY,
        [ProductId] int NOT NULL,
        [SupplierId] int NULL,
        [MovementType] int NOT NULL,
        [Quantity] int NOT NULL,
        [MovementDate] datetimeoffset NOT NULL,
        [Reason] nvarchar(250) NULL,
        CONSTRAINT [PK_InventoryMovements] PRIMARY KEY ([MovementId]),
        CONSTRAINT [CK_InventoryMovements_Quantity] CHECK ([Quantity] > 0),
        CONSTRAINT [CK_InventoryMovements_Type] CHECK (([MovementType] = 1 AND [SupplierId] IS NOT NULL) OR ([MovementType] = 2 AND [SupplierId] IS NULL AND [Reason] IS NOT NULL AND LEN([Reason]) > 0)),
        CONSTRAINT [FK_InventoryMovements_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([ProductId]),
        CONSTRAINT [FK_InventoryMovements_Suppliers_SupplierId] FOREIGN KEY ([SupplierId]) REFERENCES [Suppliers] ([SupplierId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211020630_InitialInventory'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'Description', N'Name', N'NormalizedName') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] ON;
    EXEC(N'INSERT INTO [Categories] ([CategoryId], [Description], [Name], [NormalizedName])
    VALUES (1, N''Categoría general.'', N''General'', N''GENERAL''),
    (2, N''Accesorios de computador.'', N''Periféricos'', N''PERIFÉRICOS'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'Description', N'Name', N'NormalizedName') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211020630_InitialInventory'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'SupplierId', N'Address', N'Email', N'Name', N'NormalizedName', N'Phone') AND [object_id] = OBJECT_ID(N'[Suppliers]'))
        SET IDENTITY_INSERT [Suppliers] ON;
    EXEC(N'INSERT INTO [Suppliers] ([SupplierId], [Address], [Email], [Name], [NormalizedName], [Phone])
    VALUES (1, N''Avenida Central 100'', N''contacto@example.com'', N''Distribuidora Central'', N''DISTRIBUIDORA CENTRAL'', NULL),
    (2, NULL, NULL, N''Suministros Digitales'', N''SUMINISTROS DIGITALES'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'SupplierId', N'Address', N'Email', N'Name', N'NormalizedName', N'Phone') AND [object_id] = OBJECT_ID(N'[Suppliers]'))
        SET IDENTITY_INSERT [Suppliers] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211020630_InitialInventory'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ProductId', N'CategoryId', N'Description', N'IsActive', N'MinimumStock', N'Name', N'Price', N'Stock') AND [object_id] = OBJECT_ID(N'[Products]'))
        SET IDENTITY_INSERT [Products] ON;
    EXEC(N'INSERT INTO [Products] ([ProductId], [CategoryId], [Description], [IsActive], [MinimumStock], [Name], [Price], [Stock])
    VALUES (1, 1, N''Monitor de 24 pulgadas.'', CAST(1 AS bit), 5, N''Monitor Samsung'', 12500.0, 10),
    (2, 2, N''Teclado USB.'', CAST(1 AS bit), 5, N''Teclado Logitech'', 2500.0, 20),
    (3, 2, N''Mouse óptico.'', CAST(1 AS bit), 5, N''Mouse Logitech'', 1500.0, 25),
    (4, 2, N''Audífonos con micrófono.'', CAST(1 AS bit), 5, N''Audífonos HyperX'', 4500.0, 15),
    (5, 1, N''Unidad de estado sólido.'', CAST(1 AS bit), 5, N''SSD Kingston'', 3500.0, 12)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ProductId', N'CategoryId', N'Description', N'IsActive', N'MinimumStock', N'Name', N'Price', N'Stock') AND [object_id] = OBJECT_ID(N'[Products]'))
        SET IDENTITY_INSERT [Products] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211020630_InitialInventory'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Categories_NormalizedName] ON [Categories] ([NormalizedName]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211020630_InitialInventory'
)
BEGIN
    CREATE INDEX [IX_InventoryMovements_MovementDate_MovementId] ON [InventoryMovements] ([MovementDate], [MovementId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211020630_InitialInventory'
)
BEGIN
    CREATE INDEX [IX_InventoryMovements_ProductId] ON [InventoryMovements] ([ProductId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211020630_InitialInventory'
)
BEGIN
    CREATE INDEX [IX_InventoryMovements_SupplierId] ON [InventoryMovements] ([SupplierId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211020630_InitialInventory'
)
BEGIN
    CREATE INDEX [IX_Products_CategoryId] ON [Products] ([CategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211020630_InitialInventory'
)
BEGIN
    CREATE INDEX [IX_Products_IsActive_Stock] ON [Products] ([IsActive], [Stock]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211020630_InitialInventory'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Suppliers_NormalizedName] ON [Suppliers] ([NormalizedName]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211020630_InitialInventory'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261211020630_InitialInventory', N'8.0.34');
END;
GO

COMMIT;
GO

