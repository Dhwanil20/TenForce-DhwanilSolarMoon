using System.Collections.ObjectModel;

namespace SolarMoon.Domain.JsonConversion
{
    public class JsonResult<T>
    {
        public Collection<T> Bodies { get; set; }
    }
}
