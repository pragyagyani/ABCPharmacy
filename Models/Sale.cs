namespace ABCPharmacy.Models;

public class Sale
{
    public Guid Id { get; set; }

    public Guid MedicineId { get; set; }

    public int QuantitySold { get; set; }

    public DateTime SaleDate { get; set; }
}