using System.Text.Json;
using ABCPharmacy.Models;

namespace ABCPharmacy.Repositories;

public class MedicineRepository : IMedicineRepository
{
	private readonly string _filePath;

	public MedicineRepository(IWebHostEnvironment env)
	{
		_filePath = Path.Combine(
			env.ContentRootPath,
			"Data",
			"medicines.json");
	}

	public async Task<List<Medicine>> GetAllAsync()
	{
		if (!File.Exists(_filePath))
		{
			return new List<Medicine>();
		}

		var json = await File.ReadAllTextAsync(_filePath);

		if (string.IsNullOrWhiteSpace(json))
		{
			return new List<Medicine>();
		}

		return JsonSerializer.Deserialize<List<Medicine>>(json)
			   ?? new List<Medicine>();
	}

	public async Task AddAsync(Medicine medicine)
	{
		var medicines = await GetAllAsync();

		medicines.Add(medicine);

		var json = JsonSerializer.Serialize(
			medicines,
			new JsonSerializerOptions
			{
				WriteIndented = true
			});

		await File.WriteAllTextAsync(_filePath, json);
	}

    public async Task UpdateAsync(Medicine medicine)
    {
        var medicines = await GetAllAsync();

        var existing =
            medicines.FirstOrDefault(
                m => m.Id == medicine.Id);

        if (existing == null)
            return;

        existing.Quantity = medicine.Quantity;

        var json = JsonSerializer.Serialize(
            medicines,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        await File.WriteAllTextAsync(
            _filePath,
            json);
    }

    public async Task<Medicine?> GetByIdAsync(Guid id)
    {
        var medicines =
            await GetAllAsync();

        return medicines
            .FirstOrDefault(m => m.Id == id);
    }
}