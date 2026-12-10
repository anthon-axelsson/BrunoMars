using Core.Entities;

namespace Core.Specifications;

public class VehicleSpecification : BaseSpecification<Vehicles>
{
    public VehicleSpecification(string? searchValue, string? sort) : base(c =>
        string.IsNullOrWhiteSpace(searchValue) || c.Model.ToLower().Contains(searchValue.ToLower())
    )
    {
        switch (sort)
        {
            case "priceAsc":
                AddOrderByAscending(c => c.PriceSold);
                break;
            case "priceDesc":
                AddOrderByDescending(c => c.PriceSold);
                break;
            default:
                AddOrderByAscending(c => c.Model);
                break;
        }
    }
}
