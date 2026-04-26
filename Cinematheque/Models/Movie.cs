using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Cinematheque.Models
{
    public class Movie
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Назва фільму є обов'язковою")]
        public string Title { get; set; }
        
        [Required(ErrorMessage = "Оберіть режисера")]
        public int DirectorId { get; set; }
        
        [ValidateNever]
        public Director? Director { get; set; }
    }
}
