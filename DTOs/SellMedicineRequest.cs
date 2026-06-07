namespace ABCPharmacy.DTOs;

public class SellMedicineRequest
{
    public Guid MedicineId { get; set; }

    public int QuantitySold { get; set; }
}