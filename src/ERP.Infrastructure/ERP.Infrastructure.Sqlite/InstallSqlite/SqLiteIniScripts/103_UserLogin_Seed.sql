INSERT OR REPLACE INTO [UserLogin] ([Id], [UserId], [UserName], [Password], [MachineName])
VALUES 
    (1, 1, 'admin', '123', '{{CURRENT_MACHINE}}'),
    (2, 2, 'lmartinez', '1234', 'PC-VENTAS-01'),
    (3, 3, 'cfernandez', '1234', 'PC-ALMACEN-01'),
    (4, 4, 'egomez', '1234', 'PC-CONTA-01'),
    (5, 5, 'jrodriguez', '1234', 'PC-SOPORTE-01');