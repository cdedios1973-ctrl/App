INSERT OR IGNORE INTO [User] ([Id], [Name], [Surname], [Address], [Role], [Active], [CountryIdentity])
VALUES 
    (1, 'Admin', 'De La App', 'Calle Larios, Málaga', 'ADMIN', 1, '01235678A'),
    (2, 'Laura', 'Martínez Uno', 'Avenida de Andalucía, Málaga', 'MANAGEMENT', 1, '11235678B'),
    (3, 'Carlos', 'Fernández Dos', 'Calle de las pruebas', 'ACCOUNTING', 1, '21235678C'),
    (4, 'Elena', 'Gómez Tres', 'Paseo Marítimo Pablo Ruiz Picasso', 'WAREHOUSE', 0, '31235678D'),
    (5, 'Javier', 'Rodri Cuatro', 'Calle Alcazabilla, Málaga', 'roletest', 0, '41235678E');
