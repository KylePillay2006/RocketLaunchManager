using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RocketLaunchManager.Models
{
    public enum LaunchStatus
    {
        Scheduled,
        Launched,
        Cancelled
    }

    public class Launch
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Rocket")]
        public int RocketId { get; set; }

        [Required]
        [Display(Name = "Launchpad")]
        public int LaunchpadId { get; set; }

        [Required]
        [Display(Name = "Launch Time")]
        public DateTime LaunchTime { get; set; }

        [Required]
        public LaunchStatus Status { get; set; }

        // Navigation properties
        public Rocket? Rocket { get; set; }
        public Launchpad? Launchpad { get; set; }
    }
}