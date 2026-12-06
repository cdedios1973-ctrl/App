CREATE TABLE IF NOT EXISTS [Roles] ( 
    [Id] INTEGER PRIMARY KEY,
    [Name] VARCHAR(50) NOT NULL,
    [Description] VARCHAR(150) NULL,
    [NasCanRead] INTEGER NOT NULL DEFAULT 1 CONSTRAINT [chk_Roles_NasCanRead] CHECK ([NasCanRead] IN (0, 1)),
    [NasCanWrite] INTEGER NOT NULL DEFAULT 1 CONSTRAINT [chk_Roles_NasCanWrite] CHECK ([NasCanWrite] IN (0, 1)),
    CONSTRAINT [uq_Roles_Name] UNIQUE ([Name]) 
);