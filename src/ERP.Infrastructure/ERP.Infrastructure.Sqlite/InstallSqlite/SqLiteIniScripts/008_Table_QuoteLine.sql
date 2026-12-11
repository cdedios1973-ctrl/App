CREATE TABLE IF NOT EXISTS [QuoteLine] (
    [Id] INTEGER PRIMARY KEY,
    [QuoteId] INTEGER NOT NULL,
    [LineOrder] INTEGER NOT NULL DEFAULT 1,             -- Orden visual de la línea en el documento
    [ItemId] INTEGER NOT NULL,
    [ItemName] VARCHAR(100) NOT NULL,                   -- Nombre congelado en el momento del presupuesto
    [TaxId] INTEGER NOT NULL,
    [TaxRate] INTEGER NOT NULL,                         -- Porcentaje de IVA congelado (x100, ej. 2100 = 21%)
    [Quantity] INTEGER NOT NULL,                        -- Cantidad (x100, ej. 200 = 2 uds)
    [UnitPrice] INTEGER NOT NULL,                       -- Precio unitario (x100, ej. 1250 = 12,50 €)
    [DirectDiscountAmount] INTEGER NOT NULL DEFAULT 0,  -- Descuento fijo directo en € (x100)
    [DirectDiscountPercentage] INTEGER NOT NULL DEFAULT 0, -- Descuento % directo (x100)
    [Subtotal] INTEGER NOT NULL DEFAULT 0,              -- Base imponible neta de la línea (x100)
    [Total] INTEGER NOT NULL DEFAULT 0,                 -- Total final de la línea con IVA (x100)
    [LastModifiedBy] VARCHAR(150) NOT NULL,
    CONSTRAINT [fk_QuoteLine_Quote] FOREIGN KEY ([QuoteId]) REFERENCES [Quote]([Id]),
    CONSTRAINT [fk_QuoteLine_Product] FOREIGN KEY ([ItemId]) REFERENCES [Product]([Id]),
    CONSTRAINT [fk_QuoteLine_Tax] FOREIGN KEY ([TaxId]) REFERENCES [Tax]([Id])
);

CREATE INDEX IF NOT EXISTS [idx_QuoteLine_QuoteId] ON [QuoteLine]([QuoteId]);
