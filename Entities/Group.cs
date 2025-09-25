using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Entities
{
    public class Group
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "وارد کردن اسم گروه الزامی میباشد.")]
        public string Name { get; set; }
        public List<Customer> Customers { get; set; } = new List<Customer>();
    }
}
