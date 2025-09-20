using SolarMoon.Domain.Models;

namespace SolarMoon.Domain.Interface
{
    ///<summary>
    /// A service that can be used to get data from the Solar System OpenData API<see href="https://api.le-systeme-solaire.net/"/>. 
    ///</summary>
    public interface IMoonService
    {
        Task<IEnumerable<Moon>> GetAllMoonsAsync();
    }
}
