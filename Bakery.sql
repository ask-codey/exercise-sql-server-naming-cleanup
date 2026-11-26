-- Maple Street Bakery's online orders: three tables, an index, a procedure and a few sample rows.
-- It runs, but three people wrote it, and almost every name breaks the bakery's naming standard.
-- Your job: rename everything to the standard in README.md (The standard, and Every name in plain words).
-- Keep the columns, types, rules and sample rows as they are; change only the names.
-- Run it in SSMS in your empty MapleStreetBakery database, then run NameCheck.sql.

CREATE TABLE dbo.tblCustomers (
    customer_id INT NOT NULL PRIMARY KEY,
    first_name NVARCHAR(50) NOT NULL,
    EMAIL NVARCHAR(255) NOT NULL UNIQUE
);

CREATE TABLE dbo.[Order] (
    ID INT NOT NULL PRIMARY KEY,
    CustID INT NOT NULL FOREIGN KEY REFERENCES dbo.tblCustomers (customer_id),
    Paid BIT NOT NULL DEFAULT 0
);

CREATE TABLE dbo.order_lines (
    LineID INT NOT NULL PRIMARY KEY,
    OrderID INT NOT NULL FOREIGN KEY REFERENCES dbo.[Order] (ID),
    Product NVARCHAR(100) NOT NULL,
    Qty INT NOT NULL CHECK (Qty > 0),
    unit_price DECIMAL(6, 2) NOT NULL
);

CREATE INDEX idx_lines ON dbo.order_lines (OrderID);
GO

CREATE PROCEDURE dbo.sp_PayOrder
    @id INT
AS
    UPDATE dbo.[Order] SET Paid = 1 WHERE ID = @id;
GO

INSERT INTO dbo.tblCustomers (customer_id, first_name, EMAIL)
VALUES (1, N'Ana', N'ana@example.com'), (2, N'Ben', N'ben@example.com');

INSERT INTO dbo.[Order] (ID, CustID) VALUES (1, 1), (2, 2);

INSERT INTO dbo.order_lines (LineID, OrderID, Product, Qty, unit_price)
VALUES (1, 1, N'Blueberry muffin', 4, 3.25), (2, 2, N'Sourdough loaf', 1, 6.50);
