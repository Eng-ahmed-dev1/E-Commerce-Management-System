
CREATE TABLE Users (
    Id INT IDENTITY PRIMARY KEY,
    Username NVARCHAR(50),
    Password NVARCHAR(50),
    Role NVARCHAR(10)
);
CREATE TABLE Products (
    Id INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Quantity INT NOT NULL DEFAULT 0,
    Category NVARCHAR(50) ,
    Description NVARCHAR(500)
);


CREATE TABLE Cart (
    CartID INT IDENTITY PRIMARY KEY,
    UserID INT NOT NULL,
    ProductID INT NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    FOREIGN KEY (UserID) REFERENCES Users(Id),
    FOREIGN KEY (ProductID) REFERENCES Products(Id)
);


INSERT INTO Users (Username, Password, Role)
VALUES
('admin', '123', 'Admin'),
('Ahmed', '123', 'User'),
('Mido', '123', 'User');


INSERT INTO Products (Name, Price, Quantity, Category, Description)
VALUES
('Laptop', 20000.00, 10, 'Electronics', 'High-performance laptop suitable for gaming and work'),
('Smartphone', 9500.00, 25, 'Electronics', 'Latest model smartphone with 128GB storage'),
('Headphones', 800.00, 50, 'Accessories', 'Wireless noise-cancelling headphones'),
('Smartwatch', 2500.00, 30, 'Wearables', 'Smartwatch with fitness tracking features'),
('Keyboard', 450.00, 40, 'Accessories', 'Mechanical keyboard with RGB lighting'),
('Monitor', 3800.00, 15, 'Electronics', '24-inch Full HD LED monitor'),
('Tablet', 7200.00, 12, 'Electronics', '10-inch tablet with 64GB storage and stylus'),
('Mouse', 250.00, 60, 'Accessories', 'Wireless optical mouse'),
('External Hard Drive', 1500.00, 20, 'Storage', '1TB external USB 3.0 hard drive'),
('Charger', 200.00, 80, 'Accessories', 'Fast-charging USB-C charger');

INSERT INTO Cart (UserID, ProductID, Quantity)
VALUES
(2, 1, 1),  -- Ahmed bought 1 Laptop
(2, 3, 2),  -- Ahmed bought 2 Headphones
(2, 5, 1);  -- Ahmed bought 1 Keyboard




SELECT * FROM Users;
SELECT * FROM Products;
SELECT * FROM Cart;