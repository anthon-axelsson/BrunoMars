namespace Core.Entities
{
    public class Customers : BaseEntity
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public int PhoneNumber { get; set; }
        public Address? Address { get; set; }   
    }
}