using Client.DTOs;
using Core.Entities;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Client.Extensions;

public static class CarMapping
{
    public static carListDto MapTo(this Cars car)
    {
        return new carListDto
        {
            Id = car.Id,
            Name = car.Name,
            Price = car.Price,
            ItemNumber = car.ItemNumber,
            Supplier = car.Supplier is null ? "Saknas" : car.Supplier.Name
        };
    }
}
