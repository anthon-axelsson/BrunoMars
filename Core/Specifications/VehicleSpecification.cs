using Core.Entities;

namespace Core.Specifications;

public class VehiclSpecification : BaseSpecification<Vehicles>
{
    public VehiclSpecification(string? searchValue, string? sort) : base(c =>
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

        AddInclude(c => c.Brand!);
    }
}
