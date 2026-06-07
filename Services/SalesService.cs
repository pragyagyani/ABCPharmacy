using ABCPharmacy.DTOs;
using ABCPharmacy.Models;
using ABCPharmacy.Repositories;

namespace ABCPharmacy.Services;

public class SalesService : ISalesService
{
    private readonly IMedicineRepository _medicineRepo;
    private readonly ISalesRepository _salesRepo;

    public SalesService(
        IMedicineRepository medicineRepo,
        ISalesRepository salesRepo)
    {
        _medicineRepo = medicineRepo;
        _salesRepo = salesRepo;
    }

    public async Task SellMedicineAsync(
        SellMedicineRequest request)
    {
        var medicine =
            await _medicineRepo.GetByIdAsync(
                request.MedicineId);

        if (medicine == null)
        {
            throw new Exception(
                "Medicine not found");
        }

        if (medicine.Quantity <
            request.QuantitySold)
        {
            throw new Exception(
                "Insufficient stock");
        }

        medicine.Quantity -=
            request.QuantitySold;

        await _medicineRepo.UpdateAsync(
            medicine);

        var sale = new Sale
        {
            Id = Guid.NewGuid(),
            MedicineId = medicine.Id,
            QuantitySold = request.QuantitySold,
            SaleDate = DateTime.UtcNow
        };

        await _salesRepo.AddAsync(sale);
    }
}