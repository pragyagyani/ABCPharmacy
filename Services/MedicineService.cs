using ABCPharmacy.DTOs;
using ABCPharmacy.Models;
using ABCPharmacy.Repositories;

namespace ABCPharmacy.Services;

public class MedicineService : IMedicineService
{
    private readonly IMedicineRepository _repository;

    public MedicineService(
        IMedicineRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Medicine>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task AddAsync(
        CreateMedicineRequest request)
    {
        var medicine = new Medicine
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName,
            Notes = request.Notes,
            ExpiryDate = request.ExpiryDate,
            Quantity = request.Quantity,
            Price = request.Price,
            Brand = request.Brand
        };

        await _repository.AddAsync(medicine);
    }
}