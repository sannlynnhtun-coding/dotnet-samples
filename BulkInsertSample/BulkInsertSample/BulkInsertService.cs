using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace BulkInsertSample;

public static class BulkInsertService
{
    public static async Task BulkInsertAdoNetAsync(IEnumerable<Product> products, string connectionString)
    {
        var dataTable = new DataTable();
        dataTable.Columns.Add("Id", typeof(int));
        dataTable.Columns.Add("Name", typeof(string));
        dataTable.Columns.Add("Price", typeof(decimal));
        dataTable.Columns.Add("CreatedAt", typeof(DateTime));

        foreach (var p in products)
            dataTable.Rows.Add(p.Id, p.Name, p.Price, p.CreatedAt);

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        using var bulkCopy = new SqlBulkCopy(connection)
        {
            DestinationTableName = "Products",
            BatchSize = 5000,
            BulkCopyTimeout = 120
        };

        bulkCopy.ColumnMappings.Add("Id", "Id");
        bulkCopy.ColumnMappings.Add("Name", "Name");
        bulkCopy.ColumnMappings.Add("Price", "Price");
        bulkCopy.ColumnMappings.Add("CreatedAt", "CreatedAt");

        await bulkCopy.WriteToServerAsync(dataTable);
    }

    public static async Task BulkInsertDapperAsync(IEnumerable<Product> products, string connectionString)
    {
        var dataTable = ToDataTable(products);

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        using var bulkCopy = new SqlBulkCopy(connection)
        {
            DestinationTableName = "Products",
            BatchSize = 5000,
            BulkCopyTimeout = 120
        };

        foreach (DataColumn col in dataTable.Columns)
            bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);

        await bulkCopy.WriteToServerAsync(dataTable);
    }

    private static DataTable ToDataTable(IEnumerable<Product> data)
    {
        var dt = new DataTable();
        dt.Columns.Add("Id", typeof(int));
        dt.Columns.Add("Name", typeof(string));
        dt.Columns.Add("Price", typeof(decimal));
        dt.Columns.Add("CreatedAt", typeof(DateTime));

        foreach (var p in data)
            dt.Rows.Add(p.Id, p.Name, p.Price, p.CreatedAt);

        return dt;
    }
}
