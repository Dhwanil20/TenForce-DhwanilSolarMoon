namespace SolarMoon.Domain.Interface
{
    ///<summary>
    /// An output service that can show data from the Solar System OpenData API<see href="https://api.le-systeme-solaire.net/"/> to a user via the console. 
    ///</summary>
    public interface IOutputService
    {
        Task OutputAllPlanetsAndTheirMoonsToConsole();
        Task OutputAllMoonsAndTheirMassToConsole();
        Task OutputAllPlanetsAndTheirAverageMoonGravityToConsole();
    }
}
