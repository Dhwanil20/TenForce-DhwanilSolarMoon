using log4net;
using log4net.Config;
using Microsoft.Extensions.DependencyInjection;
using SolarMoon.Domain.Constants;
using SolarMoon.Domain.Interface;
using SolarMoon.Infrastructure.Services;
using SolarMoon.Infrastructure.Utilities;
using System.Reflection;

namespace SolarMoon
{
    public class Program
    {
        static void Main(string[] args)
        {
            var serviceCollection = new ServiceCollection();
            //The ConfigureServices function configures the services.
            ConfigureServices(serviceCollection);

            //The RunServiceOperations function executes the code that can create the outputs.
            Task.Run(() => RunServiceOperations(serviceCollection));
            Console.ReadLine();
        }

        private static async Task RunServiceOperations(IServiceCollection serviceCollection)
        {
            var serviceProvider = serviceCollection.BuildServiceProvider();

            //The service provider gets the services.
            var screenOutputService = serviceProvider.GetService<IOutputService>();

            try
            {
                await Task.Run(() =>
                {
                    screenOutputService.OutputAllPlanetsAndTheirAverageMoonGravityToConsole();
                    screenOutputService.OutputAllMoonsAndTheirMassToConsole();
                    screenOutputService.OutputAllPlanetsAndTheirMoonsToConsole();
                });
            }
            catch (Exception exception)
            {
                //The users and developers can see the thrown exceptions.
                Logger.Instance.Error($"{LoggerMessage.ScreenOutputOperationFailed}{exception.Message}");
                Console.WriteLine($"{ExceptionMessage.ScreenOutputOperationFailed}{exception.Message}");
                System.Diagnostics.Debug.WriteLine($"{ExceptionMessage.ScreenOutputOperationFailed}{exception.Message}");
            }

            serviceProvider.Dispose();
        }

        private static void ConfigureServices(IServiceCollection serviceCollection)
        {

            Logger.Configure(typeof(Program));
            //The function configures all the services.
            XmlConfigurator.Configure(LogManager.GetRepository(Assembly.GetEntryAssembly()),
                new FileInfo(ConfigurationFileName.Logger));

            serviceCollection.AddHttpClient<HttpClientService>();
            serviceCollection.AddSingleton<IPlanetService, PlanetService>();
            serviceCollection.AddSingleton<IOutputService, ScreenOutputService>();
            serviceCollection.AddSingleton<IMoonService, MoonService>();
        }
    }
}
