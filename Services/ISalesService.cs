using ABCPharmacy.DTOs;

namespace ABCPharmacy.Services;

public interface ISalesService
{
    Task SellMedicineAsync(
        SellMedicineRequest request);
}