using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using GM_DataExporter.Models;

namespace GM_DataExporter.DataAccess;
public class NorthwindRepository
{
    private readonly string _connectionString;

    public NorthwindRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public List<ExportProduct> GetProducts()
    {
        var list = new List<ExportProduct>();

        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        var query = @"
            SELECT 
                c.CategoryID,
                c.CategoryName,
                c.Description,
                p.ProductID,
                p.ProductName,
                p.UnitPrice,
                p.UnitsInStock
            FROM Products p
            JOIN Categories c ON p.CategoryID = c.CategoryID";

        using var command = new SqlCommand(query, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new ExportProduct
            {
                CategoryId = (int)reader["CategoryID"],
                CategoryName = reader["CategoryName"].ToString(),
                CategoryDescription = reader["Description"].ToString(),
                ProductId = (int)reader["ProductID"],
                ProductName = reader["ProductName"].ToString(),
                UnitPrice = (decimal)reader["UnitPrice"],
                UnitsInStock = (short)reader["UnitsInStock"]
            });
        }

        return list;
    }
}

