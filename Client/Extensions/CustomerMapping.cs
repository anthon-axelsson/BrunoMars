using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class CustomerMapping
{
    public static CustomersListDto MapTo(this Customer customer)
    {
        return new CustomersListDto
        {
            Id = customer.Id,
            FirstName = customer.FirstName ?? string.Empty,
            LastName = customer.LastName ?? string.Empty,
            Email = customer.Email ?? string.Empty,
            // PhoneNumber is an int, so the leading 0 is not stored and is added back here.
            Phone = customer.PhoneNumber == 0 ? null : $"0{customer.PhoneNumber}",
            Address = customer.Address?.AddressLine ?? string.Empty,
            PostalCode = customer.Address?.PostalCode ?? string.Empty,
            City = customer.Address?.City ?? string.Empty
        };
    }
}
