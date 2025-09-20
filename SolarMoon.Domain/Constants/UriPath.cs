namespace SolarMoon.Domain.Constants
{
    public static class UriPath
    {
        public const string BaseUri = "https://api.le-systeme-solaire.net";
        private const string BodiesUri = "/rest/bodies";

        public const string GetAllPlanetsWithMoonsQueryParameters =
            BodiesUri + "?data=id,semiMajorAxis,moons,moon,rel&filter[]=isPlanet,neq,false";

        public const string GetAllMoonsWithMassQueryParameters = BodiesUri +
                                               "?data=id,mass,massValue,massExponent,massValue&filter[]=aroundPlanet,gt,null";

        public const string GetMoonByIdQueryParameters = BodiesUri + "/";
        public const string APIKey = "f09a0efb-3ea8-4eda-9529-91eb812f8ee7";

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
