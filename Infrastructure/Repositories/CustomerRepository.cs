using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CustomerRepository(BrunoContext context) : GenericRepository<Customers>(context), ICustomerRepository
{
    public async Task<Customers?> FindByRegistrationAsync(string email) => 
    await context.Customers.FirstOrDefaultAsync(v => v.Email == email);
}