using System.Security.Principal;

namespace BlazorApp1.Entities
{
    public class PhoneNumber
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Number { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
    }
}
