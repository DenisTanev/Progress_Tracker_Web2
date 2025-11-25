using System.ComponentModel.DataAnnotations;

namespace API.Dtos.InputDtos.Projects
{
    public class CreateDto
    {
        [Required(ErrorMessage = "This field is required!")]
        public int OwnerId { get; set; }
        [MinLength(8, ErrorMessage = "This field must be at least 8 symbols!")]
        public string Title { get; set; }
        [MinLength(8, ErrorMessage = "This field must be at least 8 symbols!")]
        public string Description { get; set; }
    }
}
