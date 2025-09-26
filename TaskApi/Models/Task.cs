using System.ComponentModel.DataAnnotations;

namespace TaskApi.Models
{
    public class Task
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "O campo Title é obrigatório.")]
        [MinLength(1, ErrorMessage = "O campo Title não pode ser vazio.")]
        public string Title { get; set; }
        public string Description { get; set; }

        [Required(ErrorMessage = "O campo DueDate é obrigatório.")]
        public DateTime DueDate { get; set; }   // ISO yyyy-mm-dd 
        public string Status { get; set; }    // tratado como string simples    

        
    }
}
