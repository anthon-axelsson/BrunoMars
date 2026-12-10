// Mock data for local development: 12 vehicles and 10 customers in the BrunoDb database.
// Field names and types match what EF Core's MongoDB provider expects for BrunoContext:
// PascalCase property names, the key stored as _id, every C# int stored as BSON Int32,
// and Customer.Address embedded as a sub-document.
//
// Safe to run again: each document is replaced by its _id, and other documents are left alone.
//
// Run from the repository root:
//   mongosh "mongodb://127.0.0.1:27017" --file scripts/seed-mock-data.js

const brunoDb = db.getSiblingDB("BrunoDb");

// mongosh would store some numbers as doubles, but the C# properties are int, so store every number as Int32.
function withInt32(document) {
  return Object.fromEntries(
    Object.entries(document).map(([key, value]) => [
      key,
      typeof value === "number" ? NumberInt(value)
        : value !== null && typeof value === "object" ? withInt32(value)
        : value,
    ])
  );
}

function upsertAll(collection, documents) {
  const result = collection.bulkWrite(
    documents.map(withInt32).map((document) => ({
      replaceOne: { filter: { _id: document._id }, replacement: document, upsert: true },
    }))
  );
  print(`${collection.getName()}: ${result.upsertedCount} added, ${result.modifiedCount} updated, ${collection.countDocuments()} in total`);
}

// Mileage is in km. Phone numbers come from PTS's range reserved for fiction (070-174 06 05 to 070-174 06 99);
// PhoneNumber is an int in Customer, so the leading 0 is not stored.
const vehicles = [
  { _id: 1, Brand: "Volvo", Model: "V60", YearOfProduction: 2021, Registration: "MLK 41C", Vin: "YV1ZW25UDM1000001", VehicleType: "Kombi", Color: "Silver", InteriorMaterial: "Tyg", DoorCount: "5", SeatCount: "5", PriceSold: 289000, PriceBought: 255000, NumberOfKeys: 2, Propelant: "Bensin", Power: "197 hk", Weight: "1750 kg", Mileage: 45000, NumberOfOwners: 1, Warranty: "Ja, 12 månader", WinterTires: "Ja" },
  { _id: 2, Brand: "Volvo", Model: "XC60", YearOfProduction: 2019, Registration: "RHT 582", Vin: "YV1UZA8VDK1000002", VehicleType: "SUV", Color: "Svart", InteriorMaterial: "Läder", DoorCount: "5", SeatCount: "5", PriceSold: 349000, PriceBought: 310000, NumberOfKeys: 2, Propelant: "Diesel", Power: "235 hk", Weight: "1950 kg", Mileage: 98000, NumberOfOwners: 2, Warranty: "Nej", WinterTires: "Ja, dubbade" },
  { _id: 3, Brand: "Volkswagen", Model: "Golf", YearOfProduction: 2018, Registration: "GKS 207", Vin: "WVWZZZAUZJW000003", VehicleType: "Halvkombi", Color: "Vit", InteriorMaterial: "Tyg", DoorCount: "5", SeatCount: "5", PriceSold: 159000, PriceBought: 135000, NumberOfKeys: 2, Propelant: "Bensin", Power: "130 hk", Weight: "1250 kg", Mileage: 112000, NumberOfOwners: 2, Warranty: "Nej", WinterTires: "Ja" },
  { _id: 4, Brand: "Tesla", Model: "Model 3", YearOfProduction: 2022, Registration: "EVB 19K", Vin: "5YJ3E7EB1NF000004", VehicleType: "Sedan", Color: "Vit", InteriorMaterial: "Konstläder", DoorCount: "4", SeatCount: "5", PriceSold: 399000, PriceBought: 360000, NumberOfKeys: 2, Propelant: "El", Power: "325 hk", Weight: "1850 kg", Mileage: 38000, NumberOfOwners: 1, Warranty: "Ja, batterigaranti till 2030", WinterTires: "Nej" },
  { _id: 5, Brand: "Toyota", Model: "RAV4", YearOfProduction: 2020, Registration: "PLX 734", Vin: "JTMW43FV40D000005", VehicleType: "SUV", Color: "Blå", InteriorMaterial: "Tyg", DoorCount: "5", SeatCount: "5", PriceSold: 319000, PriceBought: 285000, NumberOfKeys: 2, Propelant: "Hybrid", Power: "218 hk", Weight: "1700 kg", Mileage: 67000, NumberOfOwners: 1, Warranty: "Ja, 6 månader", WinterTires: "Ja" },
  { _id: 6, Brand: "Kia", Model: "Niro", YearOfProduction: 2023, Registration: "DWN 66F", Vin: "KNACB81GFP5000006", VehicleType: "SUV", Color: "Grå", InteriorMaterial: "Tyg", DoorCount: "5", SeatCount: "5", PriceSold: 329000, PriceBought: 298000, NumberOfKeys: 2, Propelant: "El", Power: "204 hk", Weight: "1750 kg", Mileage: 15000, NumberOfOwners: 1, Warranty: "Ja, 7 års nybilsgaranti", WinterTires: "Nej" },
  { _id: 7, Brand: "BMW", Model: "330e", YearOfProduction: 2020, Registration: "BNR 450", Vin: "WBA5P71070F000007", VehicleType: "Sedan", Color: "Svart", InteriorMaterial: "Läder", DoorCount: "4", SeatCount: "5", PriceSold: 339000, PriceBought: 302000, NumberOfKeys: 2, Propelant: "Laddhybrid", Power: "292 hk", Weight: "1815 kg", Mileage: 74000, NumberOfOwners: 2, Warranty: "Nej", WinterTires: "Ja" },
  { _id: 8, Brand: "Audi", Model: "A4 Avant", YearOfProduction: 2017, Registration: "TUC 918", Vin: "WAUZZZF41HA000008", VehicleType: "Kombi", Color: "Grå", InteriorMaterial: "Tyg", DoorCount: "5", SeatCount: "5", PriceSold: 199000, PriceBought: 172000, NumberOfKeys: 1, Propelant: "Diesel", Power: "190 hk", Weight: "1600 kg", Mileage: 145000, NumberOfOwners: 3, Warranty: "Nej", WinterTires: "Ja, dubbade" },
  { _id: 9, Brand: "Mercedes-Benz", Model: "C 200", YearOfProduction: 2019, Registration: "KVM 362", Vin: "WDD2050421R000009", VehicleType: "Sedan", Color: "Silver", InteriorMaterial: "Konstläder", DoorCount: "4", SeatCount: "5", PriceSold: 279000, PriceBought: 248000, NumberOfKeys: 2, Propelant: "Bensin", Power: "184 hk", Weight: "1520 kg", Mileage: 89000, NumberOfOwners: 2, Warranty: "Nej", WinterTires: "Nej" },
  { _id: 10, Brand: "Polestar", Model: "2", YearOfProduction: 2021, Registration: "FJL 27P", Vin: "LPSVSEDEEML000010", VehicleType: "Halvkombi", Color: "Svart", InteriorMaterial: "Konstläder", DoorCount: "5", SeatCount: "5", PriceSold: 369000, PriceBought: 330000, NumberOfKeys: 2, Propelant: "El", Power: "408 hk", Weight: "2120 kg", Mileage: 52000, NumberOfOwners: 1, Warranty: "Ja, batterigaranti till 2029", WinterTires: "Ja" },
  { _id: 11, Brand: "Skoda", Model: "Octavia Kombi", YearOfProduction: 2016, Registration: "OZA 845", Vin: "TMBJJ7NE6G0000011", VehicleType: "Kombi", Color: "Vit", InteriorMaterial: "Tyg", DoorCount: "5", SeatCount: "5", PriceSold: 119000, PriceBought: 98000, NumberOfKeys: 2, Propelant: "Diesel", Power: "150 hk", Weight: "1450 kg", Mileage: 178000, NumberOfOwners: 3, Warranty: "Nej", WinterTires: "Ja" },
  { _id: 12, Brand: "Saab", Model: "9-3 SportCombi", YearOfProduction: 2010, Registration: "HYS 093", Vin: "YS3FH55Y0A1000012", VehicleType: "Kombi", Color: "Röd", InteriorMaterial: "Tyg", DoorCount: "5", SeatCount: "5", PriceSold: 49000, PriceBought: 38000, NumberOfKeys: 1, Propelant: "Bensin", Power: "175 hk", Weight: "1500 kg", Mileage: 231000, NumberOfOwners: 4, Warranty: "Nej", WinterTires: "Nej" },
];

const customers = [
  { _id: 1, FirstName: "Anna", LastName: "Lindqvist", Email: "anna.lindqvist@example.com", PhoneNumber: 701740605, Address: { AddressLine: "Storgatan 12", PostalCode: "111 22", City: "Stockholm" } },
  { _id: 2, FirstName: "Erik", LastName: "Johansson", Email: "erik.johansson@example.com", PhoneNumber: 701740606, Address: { AddressLine: "Kungsgatan 5", PostalCode: "411 19", City: "Göteborg" } },
  { _id: 3, FirstName: "Sara", LastName: "Nilsson", Email: "sara.nilsson@example.com", PhoneNumber: 701740607, Address: { AddressLine: "Södra Förstadsgatan 40", PostalCode: "211 43", City: "Malmö" } },
  { _id: 4, FirstName: "Johan", LastName: "Karlsson", Email: "johan.karlsson@example.com", PhoneNumber: 701740608, Address: { AddressLine: "Drottninggatan 8", PostalCode: "753 10", City: "Uppsala" } },
  { _id: 5, FirstName: "Maria", LastName: "Andersson", Email: "maria.andersson@example.com", PhoneNumber: 701740609, Address: { AddressLine: "Vasagatan 21", PostalCode: "722 15", City: "Västerås" } },
  { _id: 6, FirstName: "Lars", LastName: "Persson", Email: "lars.persson@example.com", PhoneNumber: 701740610, Address: { AddressLine: "Ågatan 3", PostalCode: "582 22", City: "Linköping" } },
  { _id: 7, FirstName: "Emma", LastName: "Svensson", Email: "emma.svensson@example.com", PhoneNumber: 701740611, Address: { AddressLine: "Rådhusgatan 17", PostalCode: "702 10", City: "Örebro" } },
  { _id: 8, FirstName: "Oskar", LastName: "Gustafsson", Email: "oskar.gustafsson@example.com", PhoneNumber: 701740612, Address: { AddressLine: "Hamngatan 9", PostalCode: "252 21", City: "Helsingborg" } },
  { _id: 9, FirstName: "Linnea", LastName: "Eriksson", Email: "linnea.eriksson@example.com", PhoneNumber: 701740613, Address: { AddressLine: "Kyrkogatan 14", PostalCode: "852 32", City: "Sundsvall" } },
  { _id: 10, FirstName: "Ahmed", LastName: "Hassan", Email: "ahmed.hassan@example.com", PhoneNumber: 701740614, Address: { AddressLine: "Västra Storgatan 2", PostalCode: "553 15", City: "Jönköping" } },
];

upsertAll(brunoDb.Vehicles, vehicles);
upsertAll(brunoDb.Customers, customers);
