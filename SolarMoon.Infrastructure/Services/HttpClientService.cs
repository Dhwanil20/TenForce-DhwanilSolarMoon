using SolarMoon.Domain.Constants;
using System.Net.Http.Headers;

namespace SolarMoon.Infrastructure.Services
{
    ///<summary>
    /// A service to create the HttpClient. 
    ///</summary>
    public class HttpClientService
    {
        public HttpClient Client { get; }

        public HttpClientService(HttpClient client)
        {
            //The HTTP client is configured in the constructor.
            Client = client;
            Client.BaseAddress = new Uri(UriPath.BaseUri);
            Client.DefaultRequestHeaders.Accept.Add(new
                MediaTypeWithQualityHeaderValue(HttpClientSettings.JsonType));
            Client.DefaultRequestHeaders.Authorization = new
                AuthenticationHeaderValue("Bearer", UriPath.APIKey);
        }
    }
}
