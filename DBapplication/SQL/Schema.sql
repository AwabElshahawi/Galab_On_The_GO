-- The 15 entities from the Galab Team 7 proposal. Run in GalabTeam7Course.

CREATE TABLE [Role](name NVARCHAR(250) PRIMARY KEY NOT NULL);

CREATE TABLE [User](
    id INT IDENTITY(1,1) PRIMARY KEY,
    role NVARCHAR(250) NOT NULL REFERENCES [Role](name),
    name NVARCHAR(250) NOT NULL,
    email NVARCHAR(250) COLLATE Latin1_General_100_CI_AS NOT NULL UNIQUE,
    hash NVARCHAR(250) NOT NULL,
    phone NVARCHAR(250),
    username NVARCHAR(250) COLLATE Latin1_General_100_CI_AS NOT NULL UNIQUE,
    active INT NOT NULL DEFAULT 1 CHECK(active IN(0,1)));

CREATE TABLE Category(
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(250) UNIQUE NOT NULL);

CREATE TABLE MenuItem(
    id INT IDENTITY(1,1) PRIMARY KEY,
    category INT NOT NULL REFERENCES Category(id),
    name NVARCHAR(250) UNIQUE NOT NULL,
    description NVARCHAR(250),
    price DECIMAL(18,2) NOT NULL CHECK(price>0),
    available INT NOT NULL DEFAULT 1 CHECK(available IN(0,1)));

CREATE TABLE Orders(
    id INT IDENTITY(1,1) PRIMARY KEY,
    customer INT NOT NULL REFERENCES [User](id),
    placed DATETIME2(0) NOT NULL,
    due DATETIME2(0) NOT NULL,
    requestId UNIQUEIDENTIFIER NOT NULL,
    total DECIMAL(18,2) NOT NULL CHECK(total>0),
    status NVARCHAR(250) NOT NULL CHECK(status IN('New','Preparing','Ready','Collected','Cancelled','Unavailable')),
    UNIQUE(customer, requestId));

CREATE TABLE OrderItem(
    id INT IDENTITY(1,1) PRIMARY KEY,
    ord INT NOT NULL REFERENCES Orders(id),
    item INT NOT NULL REFERENCES MenuItem(id),
    qty INT NOT NULL CHECK(qty>0),
    price DECIMAL(18,2) NOT NULL CHECK(price>0), UNIQUE(ord,item));

CREATE TABLE Payment(
    id INT IDENTITY(1,1) PRIMARY KEY,
    ord INT UNIQUE NOT NULL REFERENCES Orders(id),
    cashier INT NOT NULL REFERENCES [User](id),
    amount DECIMAL(18,2) NOT NULL CHECK(amount>0),
    method NVARCHAR(250) NOT NULL CHECK(method IN('Cash','Card')),
    paid DATETIME2(0) NOT NULL,
    status NVARCHAR(250) NOT NULL CHECK(status IN('Paid','Refunded')),
    approver INT REFERENCES [User](id),
    refunded DATETIME2(0),[operator] INT REFERENCES [User](id));

CREATE TABLE Pickup(
    id INT IDENTITY(1,1) PRIMARY KEY,
    ord INT UNIQUE NOT NULL REFERENCES Orders(id),
    cashier INT NOT NULL REFERENCES [User](id),
    confirmed DATETIME2(0) NOT NULL);

CREATE TABLE Feedback(
    id INT IDENTITY(1,1) PRIMARY KEY,
    customer INT NOT NULL REFERENCES [User](id),
    item INT NOT NULL REFERENCES MenuItem(id),
    rating INT NOT NULL CHECK(rating BETWEEN 1 AND 5),
    comment NVARCHAR(250),
    created DATETIME2(0) NOT NULL,UNIQUE(customer,item));

CREATE TABLE Ingredient(
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(250) UNIQUE NOT NULL,
    unit NVARCHAR(250) NOT NULL,
    stock INT NOT NULL DEFAULT 0 CHECK(stock>=0),
    minimum INT NOT NULL CHECK(minimum>=0));

CREATE TABLE Recipe(item INT NOT NULL REFERENCES MenuItem(id),
    ingredient INT NOT NULL REFERENCES Ingredient(id),
    qty INT NOT NULL CHECK(qty>0),PRIMARY KEY(item,ingredient));

CREATE TABLE Supplier(
    id INT IDENTITY(1,1) PRIMARY KEY,
    name NVARCHAR(250) UNIQUE NOT NULL,
    contact NVARCHAR(250) NOT NULL);

CREATE TABLE Purchase(
    id INT IDENTITY(1,1) PRIMARY KEY,
    supplier INT NOT NULL REFERENCES Supplier(id),
    received DATETIME2(0) NOT NULL,
    total DECIMAL(18,2) NOT NULL CHECK(total>0));

CREATE TABLE PurchaseItem(
    id INT IDENTITY(1,1) PRIMARY KEY,
    batch INT NOT NULL REFERENCES Purchase(id),
    ingredient INT NOT NULL REFERENCES Ingredient(id),
    qty INT NOT NULL CHECK(qty>0),
    cost DECIMAL(18,2) NOT NULL CHECK(cost>0),UNIQUE(batch,ingredient));

CREATE TABLE InventoryTransaction(
    id INT IDENTITY(1,1) PRIMARY KEY,
    ingredient INT NOT NULL REFERENCES Ingredient(id),
    staff INT NOT NULL REFERENCES [User](id),
    ord INT REFERENCES Orders(id), -- Links usage and returns to their original order.
    kind NVARCHAR(250) NOT NULL CHECK(kind IN('Receipt','Adjustment','Usage','Shortage')),
    delta INT NOT NULL,
    created DATETIME2(0) NOT NULL,
    note NVARCHAR(250));
