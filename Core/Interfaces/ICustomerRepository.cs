using Core.Entities;

namespace Core.Interfaces;

public interface ICustomerRepository : IGenericRepository<Customers>
{
    Task<Customers?> FindByRegistrationAsync(string email);
}
