# Bulk Insert Sample (Avalonia UI / .NET 10)

Demonstrates bulk inserts with ADO.NET SqlBulkCopy and Dapper.

## Prerequisites
```sql
CREATE TABLE Products (
    Id INT PRIMARY KEY,
    Name NVARCHAR(200),
    Price DECIMAL(18,2),
    CreatedAt DATETIME2
);
```

## Folder Structure
```
BulkInsertSample.slnx
BulkInsertSample/
  BulkInsertSample.csproj
  ...
```
