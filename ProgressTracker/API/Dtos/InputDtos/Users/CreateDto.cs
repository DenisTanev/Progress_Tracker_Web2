using System.ComponentModel.DataAnnotations;

namespace API.Dtos.InputDtos.Users
{
    public class CreateDto
    {
        [MinLength(4, ErrorMessage = "This field must be at least 4 symbols!")]
        public string Username { get; set; }
        
        [MinLength(8, ErrorMessage = "This field must be at least 8 symbols!")]
        public string Password { get; set; }
        
        [Required(ErrorMessage = "This field is required!")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "This field is required!")]
        public string LastName { get; set; }
    }
}
