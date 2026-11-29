INSERT OR IGNORE INTO [User] ([Id], [Name], [Surname], [Address], [Fk_Role], [IsActive], [CountryIdentity])
VALUES 
    (1, 'Admin', 'De La App', 'Calle Larios, Málaga', 1, 1, '01235678A'),
    (2, 'Laura', 'Martínez Uno', 'Avenida de Andalucía, Málaga', 2, 1, '11235678B'),
    (3, 'Carlos', 'Fernández Dos', 'Calle de las pruebas', 3, 1, '21235678C'),
    (4, 'Elena', 'Gómez Tres', 'Paseo Marítimo Pablo Ruiz Picasso', 4, 0, '31235678D'),
    (5, 'Javier', 'Rodri Cuatro', 'Calle Alcazabilla, Málaga', 4, 1, '41235678E');
