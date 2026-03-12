namespace RocketLaunchManager.Models
{
    public class Rocket
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Manufacturer { get; set; } = "";
        public double Height { get; set; }
        public double Diameter { get; set; }
        public double Weight { get; set; }
        public string? ImageUrl { get; set; }

        // NEW PROPERTY
        public string? Description { get; set; }  // optional, allows null

        // Navigation property
        public ICollection<Launch> Launches { get; set; } = new List<Launch>();
    }
}