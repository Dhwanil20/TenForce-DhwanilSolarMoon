using SolarMoon.Domain.Models.DTOModels;
using System.Collections.ObjectModel;

namespace SolarMoon.Domain.Models
{
    public class Planet
    {
        public string Id { get; set; }
        public float SemiMajorAxis { get; set; }
        public ICollection<Moon> Moons { get; set; }
        public int avgTemp { get; set; }
        public float AverageMoonGravity
        {
            get => 0.0f;
        }

        public Planet(PlanetDto planetDto)
        {
            Id = planetDto.Id;
            SemiMajorAxis = planetDto.SemiMajorAxis;
            Moons = new Collection<Moon>();
            avgTemp = planetDto.avgTemp;
            if (planetDto.Moons != null)
            {
                foreach (MoonDto moonDto in planetDto.Moons)
                {
                    moonDto.avgTemp = this.avgTemp;
                    Moons.Add(new Moon(moonDto));
                }
            }
        }

        public bool HasMoons()
        {
            return Moons != null && Moons.Count > 0;
        }
    }
}
