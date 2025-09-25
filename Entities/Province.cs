using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Entities
{
    public class Province
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "وارد کردن نام استان الزامی میباشد")]
        public string Name { get; set; }
        public ICollection<City>? Cities { get; set; } = new List<City>();
    }
}
