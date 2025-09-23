namespace SolarMoon.Domain.Constants
{
    public static class UriPath
    {
        public const string BaseUri = "https://api.le-systeme-solaire.net";
        private const string BodiesUri = "/rest/bodies";

        public const string GetAllPlanetsWithMoonsQueryParameters = 
            BodiesUri + "?data=id,semiMajorAxis,moons,moon,avgTemp,rel&filter[]=isPlanet,neq,false";

        public const string GetAllMoonsWithMassQueryParameters = BodiesUri +
                                               "?data=id,mass,avgTemp,massValue,massExponent,massValue&filter[]=aroundPlanet,gt,null";

        public const string GetMoonByIdQueryParameters = BodiesUri + "/";
        public const string APIKey = "1c25abac-2b13-40cb-8766-6ce7cdf03c09";

        //public const string BaseUri = "https://api.le-systeme-solaire.net";
        //private const string BodiesUri = "/rest/bodies";

        //// Fixed: Corrected field name and data parameters
        //public const string GetAllPlanetsWithMoonsQueryParameters =
        //    $"{BodiesUri}?data=id,englishName,semimajorAxis,moons&filter[]=isPlanet,eq,true";

        //// Fixed: Removed duplicate massValue and improved filter
        //public const string GetAllMoonsWithMassQueryParameters = BodiesUri +
        //    "?data=id,englishName,mass,aroundPlanet&filter[]=aroundPlanet,neq,null";

        //public const string GetMoonByIdQueryParameters = BodiesUri + "/";

        //// Additional useful queries based on your needs
        //public const string GetAllPlanetsWithMoonsAndTemperature =
        //    BodiesUri + "?data=id,englishName,semimajorAxis,moons,avgTemp&filter[]=isPlanet,eq,true";

        //public const string GetAllMoonsWithTemperature = BodiesUri +
        //    "?data=id,englishName,mass,avgTemp,aroundPlanet&filter[]=aroundPlanet,neq,null";
    }
}
