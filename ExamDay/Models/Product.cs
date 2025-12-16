using System.ComponentModel.DataAnnotations;

namespace ExamDay.Models
{
    public class Product
    {
        
        public int PId { get; set; }

        [Required(ErrorMessage = "Product Name can't be blank..")]
        public string PName { get; set; }

        [Required(ErrorMessage = "Product Desc can't be blank..")]
        public string PDesc { get; set; }

        [Required(ErrorMessage = "Product Price can't be blank..")]
        [Range(1, int.MaxValue,ErrorMessage ="Product Price can't be 0..")]
        public int PPrice { get; set; }

        [Required(ErrorMessage = "Product Quantity can't be blank..")]
        [Range(1, int.MaxValue, ErrorMessage = "Product Quantity can't be 0..")]
        public int PQuantity { get; set; }


    }
}
