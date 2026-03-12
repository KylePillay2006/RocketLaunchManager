using System.ComponentModel.DataAnnotations;

namespace RocketLaunchManager.Models
{
    public class Launchpad
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = null!;

        [Required, StringLength(200)]
        public string Location { get; set; } = null!;

        [Range(1, 100)]
        public int Capacity { get; set; }

        // Navigation property
        public ICollection<Launch> Launches { get; set; } = new List<Launch>();
    }
}