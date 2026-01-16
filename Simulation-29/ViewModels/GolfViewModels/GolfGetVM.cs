using Simulation_29.Models;

namespace Simulation_29.ViewModels.GolfViewModels
{
    public class GolfGetVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public decimal Ticket { get; set; }
        public string Location { get; set; } = string.Empty;
        public DateOnly Time { get; set; }
        public string CategoryName { get; set; } = string.Empty;

    }
}
