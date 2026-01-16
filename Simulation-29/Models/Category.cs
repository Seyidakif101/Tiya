using Simulation_29.Models.Common;

namespace Simulation_29.Models
{
    public class Category:BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<Golf> Golves { get; set; } = [];
    }
}
