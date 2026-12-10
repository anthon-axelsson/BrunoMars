using System;
using Core.Entities;

namespace Core.Interfaces;

public interface IVehicleRepository : IGenericRepository<Vehicles>
{
    Task<Vehicles?> FindByRegistrationAsync(string registration);
}
