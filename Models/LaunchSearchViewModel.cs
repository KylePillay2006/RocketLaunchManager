// ViewModels/LaunchSearchViewModel.cs
using Microsoft.AspNetCore.Mvc.Rendering;
using RocketLaunchManager.Models;

namespace RocketLaunchManager.ViewModels
{
    public class LaunchSearchViewModel
    {
        // Filter inputs
        public int? RocketId { get; set; }
        public int? LaunchpadId { get; set; }
        public LaunchStatus? Status { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }

        // Results
        public List<Launch> Results { get; set; } = new();

        // Dropdown options
        public SelectList? Rockets { get; set; }
        public SelectList? Launchpads { get; set; }
        public SelectList? Statuses { get; set; }
    }
}