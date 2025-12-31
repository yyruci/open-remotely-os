using System.Net.Http;
using System.Text.Json;

namespace RemotelyOS.Shared.Geo
{
    public class LocationHelper
    {
        private static readonly HttpClient _httpClient = new()
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        public static Response? GetGeoInformation()
        {
            try
            {
                const string strUrl = "https://qifu-api.baidubce.com/ip/local/geo/v1/district";
                using var request = new HttpRequestMessage(HttpMethod.Get, strUrl);
                using var httpResponse = _httpClient.Send(request);
                httpResponse.EnsureSuccessStatusCode();
                
                using var stream = httpResponse.Content.ReadAsStream();
                var response = JsonSerializer.Deserialize<Response>(stream);
                if (response?.code == "Success")
                    return response;
            }
            catch { }

            return null;
        }

        public class Response
        {

            public string code { get; set; }


            public data data { get; set; }

            public bool charge { get; set; }

            public string msg { get; set; }

            public string ip { get; set; }

            public string coordsys { get; set; }
        }

        public class data
        {
            public string continent { get; set; }
            public string country { get; set; }
            public string zipcode { get; set; }
            public string timezone { get; set; }
            public string accuracy { get; set; }
            public string owner { get; set; }
            public string isp { get; set; }
            public string source { get; set; }
            public string areacode { get; set; }
            public string adcode { get; set; }
            public string asnumber { get; set; }
            public string lat { get; set; }
            public string lng { get; set; }
            public string radius { get; set; }
            public string prov { get; set; }
            public string city { get; set; }
            public string district { get; set; }
        }
    }
}
