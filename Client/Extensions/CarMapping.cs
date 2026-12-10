using Client.DTOs;
using Core.Entities;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Client.Extensions;

public static class CarMapping
{
    public static VehicleListDto MapTo(this Vehicles vehicles)
    {
        return new VehicleListDto
        {
            Id = vehicles.Id,
            Brand = vehicles.Brand,
            Model = vehicles.Model,
            Price = vehicles.PriceSold
        };
    }
}
