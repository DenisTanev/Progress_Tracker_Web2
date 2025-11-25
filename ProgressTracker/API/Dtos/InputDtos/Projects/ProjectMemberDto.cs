using System.ComponentModel.DataAnnotations;

namespace API.Dtos.InputDtos.Projects
{
    public class ProjectMemberDto
    {
        [Required(ErrorMessage = "This field is required!")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "This field is required!")]
        public int ProjectId { get; set; }
    }
}
