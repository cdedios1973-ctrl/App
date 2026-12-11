CREATE TABLE IF NOT EXISTS [Tax] ( 
    [Id] INTEGER PRIMARY KEY,
    [Name] VARCHAR(100) NOT NULL,
    [Year] VARCHAR(4) NOT NULL,
    [Observation] VARCHAR(100) NULL,
    [Value] INTEGER NOT NULL,
    [ApplyDate] TEXT NOT NULL,
    [IsActive] INTEGER NOT NULL DEFAULT 1 CONSTRAINT [chk_Tax_IsActive] CHECK ([IsActive] IN (0, 1)),
    CONSTRAINT [uq_Tax_Name_Year] UNIQUE ([Name], [Year]) 
);
-- Value = Multiplicado por 100 (ej. 2100 para 21%)
-- En SQLite las fechas van en TEXT (ISO-8601: 'YYYY-MM-DD')