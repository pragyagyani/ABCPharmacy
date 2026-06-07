using ABCPharmacy.Models;

namespace ABCPharmacy.Repositories;

public interface IMedicineRepository
{
    Task<List<Medicine>> GetAllAsync();

    Task AddAsync(Medicine medicine);

    Task UpdateAsync(Medicine medicine);

    Task<Medicine?> GetByIdAsync(Guid id);
}