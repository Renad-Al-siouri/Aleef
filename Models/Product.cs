using System.ComponentModel.DataAnnotations;

namespace Renad_FinalProject.Models
{
    public class Product
    {
        public int productId { get; set; }

        [Display(Name = "Product Name")]
        [Required(ErrorMessage = "Product Name Must be Entered")]
        public string Name { get; set; }

        public string Description { get; set; }
        
        public string Category { get; set; }


        [Required]
        public int Price { get; set; }


        [Display(Name = "Photo")]
        
        public String? PImage { get; set; }


        public int UserId { get; set; }

        public User? User { get; set; }


    }
}
