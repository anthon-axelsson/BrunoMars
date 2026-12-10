using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CustomerRepository(BrunoContext context) : GenericRepository<Customer>(context), ICustomerRepository
{
    public async Task<Customer?> FindByRegistrationAsync(string email) => 
    await context.Customers.FirstOrDefaultAsync(v => v.Email == email);
}