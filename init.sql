CREATE DATABASE InvoiceAbhishekDb;
GO

USE InvoiceAbhishekDb;
GO

CREATE TABLE Invoices
(
    InvoiceID INT PRIMARY KEY,
    CustomerName VARCHAR(100) NOT NULL
);

CREATE TABLE InvoiceItems
(
    ItemID INT PRIMARY KEY,
    InvoiceID INT NOT NULL,
    Name VARCHAR(100) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,

    CONSTRAINT FK_InvoiceItems_Invoices
        FOREIGN KEY (InvoiceID)
        REFERENCES Invoices(InvoiceID)
);

INSERT INTO Invoices
(
    InvoiceID,
    CustomerName
)
VALUES
(
    1,
    'Abhishek Katkam'
);

INSERT INTO Invoices
(
    InvoiceID,
    CustomerName
)
VALUES
(
    2,
    'Miraj Khadge'
);

INSERT INTO InvoiceItems
(
    ItemID,
    InvoiceID,
    Name,
    Price
)
VALUES
(
    1,
    1,
    'Guerilla 450',
    5000.99
);

INSERT INTO InvoiceItems
(
    ItemID,
    InvoiceID,
    Name,
    Price
)
VALUES
(
    2,
    1,
    'Continental GT 650',
    29.99
);


INSERT INTO InvoiceItems
(
    ItemID,
    InvoiceID,
    Name,
    Price
)
VALUES
(
    3,
    2,
    'CBD 350',
    4000.99
);

INSERT INTO InvoiceItems
(
    ItemID,
    InvoiceID,
    Name,
    Price
)
VALUES
(
    4,
    2,
    'Hunter 350',
    5600.83
);