using BlazorApp1.Entities;

namespace BlazorApp1.ValueObject
{
    public class Address
    {
        public Province? Province { get; set; }
        public City? City { get; set; }
        public string? AddressDescription { get; set; }
    }
}
