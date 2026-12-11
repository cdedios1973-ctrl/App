CREATE TABLE IF NOT EXISTS [Quote] (
    [Id] INTEGER PRIMARY KEY,
    [Serie] VARCHAR(20) NOT NULL,               -- Ej. 'P2026'
    [Number] INTEGER NOT NULL,                  -- Numeración correlativa dentro de la serie
    [QuoteDate] TEXT NOT NULL,                  -- ISO-8601 ('YYYY-MM-DD HH:MM:SS')
    [ValidUntil] TEXT NULL,                     -- Fecha de validez del presupuesto ('YYYY-MM-DD')
    [CustomerId] INTEGER NULL,                  -- NULL si es presupuesto rápido sin ficha de cliente
    [CustomerName] VARCHAR(150) NOT NULL,       -- Congelado en el momento de emitir (ej. 'Cliente Contado')
    [CustomerCIF] VARCHAR(30) NULL,             -- NIF/CIF congelado para impresión
    [Status] INTEGER NOT NULL DEFAULT 0         -- 0: Borrador, 1: Enviado, 2: Aceptado, 3: Rechazado
        CONSTRAINT [chk_Quote_Status] CHECK ([Status] IN (0, 1, 2, 3)),
    [TaxableBase] INTEGER NOT NULL DEFAULT 0,   -- Base imponible total (x100)
    [TaxAmount] INTEGER NOT NULL DEFAULT 0,     -- Cuota total de IVA (x100)
    [Total] INTEGER NOT NULL DEFAULT 0,         -- Importe total del presupuesto (x100)
    [Observations] TEXT NULL,
    [LastModifiedBy] VARCHAR(150) NOT NULL,
    CONSTRAINT [uq_Quote_Serie_Number] UNIQUE ([Serie], [Number])
    -- NOTA, Añadir: CONSTRAINT [fk_Quote_Customer] FOREIGN KEY ([CustomerId]) REFERENCES [Customer]([Id]) cuando se cree tabla Customer
);
CREATE INDEX IF NOT EXISTS [idx_Quote_Date] ON [Quote]([QuoteDate]);

--la clave foranea fk_family mas adelante.