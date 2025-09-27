using System.ComponentModel.DataAnnotations;

namespace Renad_FinalProject.Models
{
    public class PetViewModel

    {
        public int petId { get; set; }


        [Display(Name = "Name")]
        [Required(ErrorMessage = "Pet Name Must be Entered")]
        public string petName { get; set; }

        public string petType { get; set; }
        [Required]

        public String Age { get; set; }

        public String Gender { get; set; }

        public String Location { get; set; }

        [Required]
        public String? Discription { get; set; }
        [Display(Name = "Photo")]
        
        public String? PImage { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }
    }
}
