using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Cinematheque.Models
{
    public class Director
    {
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; }

        [ValidateNever]
        public List<Movie> Movies { get; set; } = new List<Movie>();
    }
}
