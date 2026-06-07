using ABCPharmacy.DTOs;
using ABCPharmacy.Models;

namespace ABCPharmacy.Services;

public interface IMedicineService
{
    Task<List<Medicine>> GetAllAsync();

    Task AddAsync(CreateMedicineRequest request);
}