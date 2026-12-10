using Core.Entities;

namespace Core.Interfaces;

public interface ICustomerRepository : IGenericRepository<Customer>
{
    Task<Customer?> FindByRegistrationAsync(string email);
}
