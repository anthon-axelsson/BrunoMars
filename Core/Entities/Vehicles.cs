using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class Vehicles : BaseEntity
    {
        public int Id { get; set; }
        public string? Brand { get; set; }
        public string? Model { get; set; }
        public int YearOfProduction { get; set; }
        public string? Registration { get; set; }
        public string? Vin { get; set; }
        public string? VehicleType { get; set; }
        public string? Color { get; set; }
        public string? InteriorMaterial { get; set; }
        public string? DoorCount { get; set; }
        public string? SeatCount { get; set; }
        public int PriceSold { get; set; }
        public int PriceBought { get; set; }
        public int NumberOfKeys { get; set; }
        public string? Propelant { get; set; }
        public string? Power { get; set; }
        public string? Weight { get; set; }
        public int Mileage { get; set; }
        public int NumberOfOwners { get; set; }
        public string? Warranty { get; set; }
        public string? WinterTires { get; set; }
    }
}