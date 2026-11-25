CREATE TABLE IF NOT EXISTS [Roles] ( 
    [Id] INTEGER PRIMARY KEY,
    [Name] VARCHAR(50) NOT NULL,
    [Description] VARCHAR(150) NULL,
    CONSTRAINT [uq_Roles_Name] UNIQUE ([Name]) 
);