# Transaction Sample (Avalonia UI / .NET 10)

Shows transactions in ADO.NET, Dapper, and EF Core.

## Prerequisites
```sql
CREATE TABLE Orders (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT,
    OrderDate DATETIME2
);

CREATE TABLE OrderDetails (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT,
    ProductId INT,
    Quantity INT
);
```

## Folder Structure
```
TransactionSample.slnx
TransactionSample/
  TransactionSample.csproj
  ...
```
