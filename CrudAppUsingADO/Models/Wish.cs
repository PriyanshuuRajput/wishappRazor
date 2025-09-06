using System.ComponentModel.DataAnnotations;

namespace CrudAppUsingADO.Models
{
    public class Wish
    {
        
        public int Id { get; set; }
        [Required]
        public required string Title { get; set; }

        [Required]
        public string? Description { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        [Required]
        public int? Status { get; set; }
    }
}
