using GM_DataExporter.DataAccess;
using GM_DataExporter.DataWriter;
using GM_DataExporter.Exceptions;
using GM_DataExporter.Models;

try
{
    var connectionString =
        "Server=localhost\\SQLEXPRESS;Database=Northwind;Integrated Security=True;TrustServerCertificate=True;";

    var repository = new NorthwindRepository(connectionString);

    var data = repository.GetProducts();

    if (!data.Any())
        throw new DataExportException("No data found to export.");

    var writer = new TsvDataWriter<ExportProduct>();

    writer.Write("products.tsv", data);

    Console.WriteLine("TSV file generated successfully.");
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}