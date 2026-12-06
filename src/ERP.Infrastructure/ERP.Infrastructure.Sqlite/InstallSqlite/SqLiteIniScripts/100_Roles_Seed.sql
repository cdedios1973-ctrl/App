INSERT OR IGNORE INTO [Roles] ([Id], [Name], [Description], [NasCanRead], [NasCanWrite])
VALUES 
    (1, 'ADMIN', 'Application level Manager', 1 , 1),
    (2, 'MANAGEMENT', 'Orders, Delivery Notes, Billing', 1, 0),
    (3, 'ACCOUNTING', 'Accounting Chief', 1, 1),
    (4, 'WAREHOUSE', 'Oders Reception and Delivery', 0, 0);
