using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class VehicleRepository(BrunoContext context) : GenericRepository<Vehicles>(context), IVehicleRepository
{
    public async Task<Vehicles?> FindByRegistrationAsync(string registration) => 
    await context.Vehicles.FirstOrDefaultAsync(v => v.Registration == registration);
}
