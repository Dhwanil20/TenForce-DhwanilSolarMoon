using log4net;

namespace SolarMoon.Infrastructure.Utilities
{
    public class Logger
    {
        public static ILog Instance;
        public Logger()
        {
                
        }
        public static void Configure(Type type)
        {
            Instance = LogManager.GetLogger(type);
        }
    }
}
