using System.ComponentModel.DataAnnotations;

namespace Renad_FinalProject.Models
{
    public class User
    {
        public int UserId { get; set; }


        [Display(Name = "First Name")]
        [Required(ErrorMessage = "First Name Must be Entered")]
        [StringLength(maximumLength: 15, MinimumLength = 3,ErrorMessage = "Name length Must be 3-15 char")]
        public string FirstName { get; set; }


        [Display(Name = "Last Name")]
        [Required(ErrorMessage = "Last Name Must be Entered")]
        [StringLength(maximumLength: 15, MinimumLength = 3, ErrorMessage = "Name length Must be 3-15 char")]
        public string LastName { get; set; }


        [Required(ErrorMessage ="Must be Example@Example.com")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }


        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.PhoneNumber)]
        [StringLength(10,ErrorMessage = "Phone Number Must be 10 Numbers")]
        public String PhoneNumber { get; set; }


    }
}
