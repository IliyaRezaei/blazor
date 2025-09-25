using System.ComponentModel.DataAnnotations;
using System.Numerics;

namespace BlazorApp1.Entities
{
    public class City
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "وارد کردن نام شهر الزامی میباشد")]
        public string Name { get; set; }
        [Required(ErrorMessage = "استان را انتخاب کنید"), Range(1, Int32.MaxValue, ErrorMessage = "استان را انتخاب کنید")]
        public int ProvinceId { get; set; }
        public Province Province { get; set; }
    }
}
