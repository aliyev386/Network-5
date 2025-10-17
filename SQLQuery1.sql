Create Database CarGalary
Use CarGalary


CREATE TABLE Car
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Make NVARCHAR(100) NOT NULL,
    Model NVARCHAR(100) NOT NULL,
    Year SMALLINT NOT NULL,
    VIN NVARCHAR(50) UNIQUE NOT NULL,
    Color NVARCHAR(50) NOT NULL
);


INSERT INTO Cars (Make, Model, Year, VIN, Color) VALUES
('BMW', '320i', 2018, 'VIN0005', 'Gray'),
('Honda', 'Civic', 2019, 'VIN0002', 'Black'),
('Toyota', 'Camry', 2020, 'VIN0001', 'White'),
('Chevrolet', 'Malibu', 2022, 'VIN0004', 'Red'),
('Ford', 'Focus', 2021, 'VIN0003', 'Blue'),
('Audi', 'A4', 2020, 'VIN0007', 'White'),
('Mercedes', 'C200', 2023, 'VIN0006', 'Silver'),
('Hyundai', 'Elantra', 2019, 'VIN0008', 'Blue'),
('Kia', 'Optima', 2021, 'VIN0009', 'Black');

