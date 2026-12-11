CREATE TABLE IF NOT EXISTS [Product] ( 
    [Id] INTEGER PRIMARY KEY,
    [TaxId] INTEGER NOT NULL,
    [Name] VARCHAR(100) NOT NULL,
    [Observation] VARCHAR(200) NULL,
    [Price] INTEGER NOT NULL DEFAULT 0, -- Multiplicado por 100 (céntimos)
    [IsActive] INTEGER NOT NULL DEFAULT 1 CONSTRAINT [chk_Product_IsActive] CHECK ([IsActive] IN (0, 1)),
    [LastModifiedBy] VARCHAR(150) NOT NULL,
    CONSTRAINT [uq_Product_Name] UNIQUE ([Name]),
    CONSTRAINT [fk_Product_Tax] FOREIGN KEY ([TaxId]) REFERENCES [Tax]([Id])

-- NOTA: Se añadira la clave foranea fk_family mas adelante.