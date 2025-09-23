namespace SolarMoon.Domain.Models.DTOModels
{
    public class PlanetDto
    {
        public string Id { get; set; }
        public float SemiMajorAxis { get; set; }
        public ICollection<MoonDto> Moons { get; set; }
        public int avgTemp { get; set; }
    }
}