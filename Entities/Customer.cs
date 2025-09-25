using BlazorApp1.ValueObject;
using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "وارد کردن نام الزامی میباشد.")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "وارد کردن نام خانوادگی الزامی میباشد.")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "وارد کردن آدرس الزامی میباشد.")]
        public Address? Address { get; set; }
        public int GroupId { get; set; }
        public Group? Group { get; set; }
        public List<PhoneNumber>? PhoneNumbers { get; set; } = new List<PhoneNumber>();
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
