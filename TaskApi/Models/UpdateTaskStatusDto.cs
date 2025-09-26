using System.ComponentModel.DataAnnotations;

namespace TaskApi.Models
{
    public class UpdateTaskStatusDto
    {
        [Required]
        public string Status { get; set; }
    }
}
