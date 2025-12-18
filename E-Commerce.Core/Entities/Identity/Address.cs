namespace E_Commerce.Core.Entities.Identity
{
    public class Address
    {
        public int Id { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string UserAppId { get; set; } //forhen key
        public string Country { get; set; }
    }
}