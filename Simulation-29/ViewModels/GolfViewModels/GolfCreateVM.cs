using Simulation_29.Models;
using System.ComponentModel.DataAnnotations;

namespace Simulation_29.ViewModels.GolfViewModels
{
    public class GolfCreateVM
    {
        public int Id { get; set; }
        [Required, MaxLength(256), MinLength(3)]
        public string Name { get; set; } = string.Empty;
        [Required,MaxLength(256),MinLength(3)]
        public string Description { get; set; } = string.Empty;
        [Required]
        public IFormFile Image { get; set; } = null!;
        [Required,Range(0,double.MaxValue)]
        public decimal Ticket { get; set; }
        [Required,MaxLength(256),MinLength(3)]
        public string Location { get; set; } = string.Empty;
        [Required]
        public DateOnly Time { get; set; }
        [Required]
        public int CategoryId { get; set; }
    }
}
