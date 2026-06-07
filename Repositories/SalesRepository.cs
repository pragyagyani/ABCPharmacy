using System.Text.Json;
using ABCPharmacy.Models;

namespace ABCPharmacy.Repositories;

public class SalesRepository : ISalesRepository
{
    private readonly string _filePath;

    public SalesRepository(IWebHostEnvironment env)
    {
        _filePath = Path.Combine(
            env.ContentRootPath,
            "Data",
            "sales.json");
    }

    public async Task AddAsync(Sale sale)
    {
        List<Sale> sales = new();

        if (File.Exists(_filePath))
        {
            var json =
                await File.ReadAllTextAsync(_filePath);

            sales =
                JsonSerializer.Deserialize<List<Sale>>(json)
                ?? new();
        }

        sales.Add(sale);

        await File.WriteAllTextAsync(
            _filePath,
            JsonSerializer.Serialize(
                sales,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }));
    }
}