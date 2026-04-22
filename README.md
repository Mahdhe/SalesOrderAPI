# SalesOrderAPI — Backend README

## Overview
This is the backend of the Sales Order Web Application built using **.NET 9 Web API** following a Layered (N-Tier) Architecture. It provides RESTful API endpoints consumed by the React frontend.

---

## Tech Stack

| Technology | Version |
|---|---|
| .NET | 9.0 |
| ASP.NET Core Web API | 9.0 |
| Entity Framework Core | 9.0.4 |
| SQL Server | Any recent version |
| AutoMapper | 12.0.1 |
| Swashbuckle (Swagger) | 6.9.0 |

---

## Architecture

The project follows a **Layered (N-Tier) Architecture**:

```
SalesOrderAPI/
├── Controllers/          # API Layer - routing and HTTP handling
├── Models/               # DTOs (Data Transfer Objects)
├── Domain/
│   └── Entities/         # Domain Layer - entity models
├── Application/
│   ├── Interfaces/       # Business Logic interfaces
│   └── Services/         # Business Logic Layer
└── Infrastructure/
    ├── Data/             # DbContext (AppDbContext)
    └── Repositories/     # Data Access Layer
```

---

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) 

---

## Getting Started

### 1. Clone the Repository
```bash
git clone <your-repo-url>
cd SalesOrderApp/SalesOrderAPI
```

### 2. Configure the Database Connection
Open `appsettings.json` and update the connection string:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "YOUR_CONNECTION_STRING_HERE"
  }
}
```
> If using a named instance like SQLEXPRESS, use: `Server=.\\SQLEXPRESS`

### 3. Set Up the Database
Open **SQL Server Management Studio (SSMS)**, connect to your server, and run the SQL scripts below to create the database and tables.

### 4. Run the Application
```bash
dotnet run
```
Or press **F5** in Visual Studio.

The API will be available at:
```
https://localhost:7229
```
Swagger UI:
```
https://localhost:7229/swagger
```

---

## Database Setup

### Create Database
```sql
CREATE DATABASE SalesOrderDB;
GO
USE SalesOrderDB;
GO
```

---

## Database Table Structure

### 1. `Client` Table
Stores customer information used in the sales order form.

```sql
CREATE TABLE Client (
    ClientId    INT PRIMARY KEY IDENTITY,
    ClientName  NVARCHAR(200) NOT NULL,
    Address1    NVARCHAR(200),
    Address2    NVARCHAR(200),
    Address3    NVARCHAR(200),
    City        NVARCHAR(100),
    State       NVARCHAR(100),
    PostCode    NVARCHAR(20)
);
```

| Column | Type | Description |
|---|---|---|
| ClientId | INT | Primary key, auto-increment |
| ClientName | NVARCHAR(200) | Customer full name |
| Address1 | NVARCHAR(200) | Address line 1 |
| Address2 | NVARCHAR(200) | Address line 2 |
| Address3 | NVARCHAR(200) | Address line 3 |
| City | NVARCHAR(100) | City |
| State | NVARCHAR(100) | State / Province |
| PostCode | NVARCHAR(20) | Postal code |

---

### 2. `Item` Table
Stores product/item information for the order line items.

```sql
CREATE TABLE Item (
    ItemId      INT PRIMARY KEY IDENTITY,
    ItemCode    NVARCHAR(50) NOT NULL UNIQUE,
    Description NVARCHAR(200) NOT NULL,
    Price       DECIMAL(18,2) NOT NULL
);
```

| Column | Type | Description |
|---|---|---|
| ItemId | INT | Primary key, auto-increment |
| ItemCode | NVARCHAR(50) | Unique item code (e.g. ITM001) |
| Description | NVARCHAR(200) | Item description |
| Price | DECIMAL(18,2) | Unit price |

---

### 3. `SalesOrder` Table
Stores the order header information.

```sql
CREATE TABLE SalesOrder (
    SalesOrderId  INT PRIMARY KEY IDENTITY,
    ClientId      INT NOT NULL REFERENCES Client(ClientId),
    InvoiceNo     NVARCHAR(50),
    InvoiceDate   DATE,
    ReferenceNo   NVARCHAR(100),
    TotalExcl     DECIMAL(18,2),
    TotalTax      DECIMAL(18,2),
    TotalIncl     DECIMAL(18,2),
    CreatedAt     DATETIME DEFAULT GETDATE()
);
```

| Column | Type | Description |
|---|---|---|
| SalesOrderId | INT | Primary key, auto-increment |
| ClientId | INT | Foreign key → Client.ClientId |
| InvoiceNo | NVARCHAR(50) | Invoice number (e.g. IN001) |
| InvoiceDate | DATE | Date of invoice |
| ReferenceNo | NVARCHAR(100) | Reference number |
| TotalExcl | DECIMAL(18,2) | Total amount excluding tax |
| TotalTax | DECIMAL(18,2) | Total tax amount |
| TotalIncl | DECIMAL(18,2) | Total amount including tax |
| CreatedAt | DATETIME | Record creation timestamp |

---

### 4. `SalesOrderLine` Table
Stores the individual line items for each sales order.

```sql
CREATE TABLE SalesOrderLine (
    LineId          INT PRIMARY KEY IDENTITY,
    SalesOrderId    INT NOT NULL REFERENCES SalesOrder(SalesOrderId),
    ItemId          INT NOT NULL REFERENCES Item(ItemId),
    Note            NVARCHAR(500),
    Quantity        DECIMAL(18,2),
    Price           DECIMAL(18,2),
    TaxRate         DECIMAL(5,2),
    ExclAmount      DECIMAL(18,2),
    TaxAmount       DECIMAL(18,2),
    InclAmount      DECIMAL(18,2)
);
```

| Column | Type | Description |
|---|---|---|
| LineId | INT | Primary key, auto-increment |
| SalesOrderId | INT | Foreign key → SalesOrder.SalesOrderId |
| ItemId | INT | Foreign key → Item.ItemId |
| Note | NVARCHAR(500) | Optional note for the line |
| Quantity | DECIMAL(18,2) | Quantity ordered |
| Price | DECIMAL(18,2) | Unit price at time of order |
| TaxRate | DECIMAL(5,2) | Tax rate percentage |
| ExclAmount | DECIMAL(18,2) | Quantity × Price |
| TaxAmount | DECIMAL(18,2) | ExclAmount × TaxRate / 100 |
| InclAmount | DECIMAL(18,2) | ExclAmount + TaxAmount |

---

### Amount Calculation Logic
```
ExclAmount = Quantity × Price
TaxAmount  = ExclAmount × TaxRate / 100
InclAmount = ExclAmount + TaxAmount
```

---

### Database Relationships

```
Client (1) ──────── (many) SalesOrder
                              │
                              │ (1)
                              │
                           (many)
                        SalesOrderLine
                              │
                              │ (many)
                              │
                             (1)
                            Item
```

---

### Sample Data

```sql
-- Sample Clients
INSERT INTO Client (ClientName, Address1, Address2, City, State, PostCode)
VALUES
('John Fernando',     'No. 12, Main Street', 'Colombo 03',  'Colombo', 'Western',  '00300'),
('Priya Silva',       'No. 45, Galle Road',  'Dehiwala',    'Colombo', 'Western',  '10350'),
('Kamal Perera',      'No. 7, Temple Road',  'Peradeniya',  'Kandy',   'Central',  '20000'),
('Nimal Bandara',     'No. 3, Lake Drive',   'Kandy',       'Kandy',   'Central',  '20100'),
('Sunil Jayawardena', 'No. 89, Beach Road',  'Galle Fort',  'Galle',   'Southern', '80000');

-- Sample Items
INSERT INTO Item (ItemCode, Description, Price)
VALUES
('ITM001', 'Laptop Computer',  150000.00),
('ITM002', 'Wireless Mouse',     2500.00),
('ITM003', 'USB Keyboard',       3500.00),
('ITM004', 'Monitor 24 inch',   45000.00),
('ITM005', 'HDMI Cable',           800.00),
('ITM006', 'USB Hub 4 Port',     1500.00),
('ITM007', 'Webcam HD',          8500.00);
```

---

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/clients` | Get all clients |
| GET | `/api/clients/{id}` | Get client by ID (for address autofill) |
| GET | `/api/items` | Get all items |
| GET | `/api/salesorders` | Get all sales orders (Home screen) |
| GET | `/api/salesorders/{id}` | Get sales order by ID (edit mode) |
| POST | `/api/salesorders` | Create new sales order |
| PUT | `/api/salesorders/{id}` | Update existing sales order |

---

## NuGet Packages

```
Microsoft.EntityFrameworkCore.SqlServer        9.0.4
Microsoft.EntityFrameworkCore.Tools            9.0.4
AutoMapper.Extensions.Microsoft.DependencyInjection  12.0.1
Swashbuckle.AspNetCore                         6.9.0
```

---

## CORS Configuration
The backend is configured to allow requests from the React frontend running on `http://localhost:3000`.

Configured in `Program.cs`:
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});
```