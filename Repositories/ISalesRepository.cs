using ABCPharmacy.Models;

namespace ABCPharmacy.Repositories;

public interface ISalesRepository
{
    Task AddAsync(Sale sale);
}