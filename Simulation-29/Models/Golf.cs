using Simulation_29.Models.Common;

namespace Simulation_29.Models
{
    public class Golf:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public decimal Ticket { get; set; }
        public string Location { get; set; } = string.Empty;
        public DateOnly Time { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}
