using SolarMoon.Domain.Models.DTOModels;

namespace SolarMoon.Domain.Models
{
    public class Moon
    {
        public string Id { get; set; }
        public float MassValue { get; set; }
        public float MassExponent { get; set; }
        public int avgTemp { get; set; }
        public Moon(MoonDto moonDto)
        {
            Id = moonDto.Id;
            MassValue = moonDto.MassValue;
            MassExponent = moonDto.MassExponent;
            avgTemp = moonDto.avgTemp;
        }
    }
}
