using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Shared.Geo
{
    public class LocationHelper
    {
        //public static string GetIP()
        //{
        //    try
        //    {
        //        string strUrl = "https://qifu-api.baidubce.com/ip/local/geo/v1/district";//获得IP的网址
        //        Uri uri = new Uri(strUrl);
        //        WebRequest webreq = WebRequest.Create(uri);
        //        Stream s = webreq.GetResponse().GetResponseStream();
        //        StreamReader sr = new StreamReader(s, Encoding.Default);
        //        var response = JsonConvert.DeserializeObject<Response>(sr.ReadToEnd());
        //        if (response.success)
        //            return response.data;
        //    }
        //    catch (Exception ex) { }


        //    return "未获取";
        //}

        public static Response GetGeoInformation()
        {
            try
            {
                string strUrl = "https://qifu-api.baidubce.com/ip/local/geo/v1/district";//获得IP的网址
                Uri uri = new Uri(strUrl);
                WebRequest webreq = WebRequest.Create(uri);
                Stream s = webreq.GetResponse().GetResponseStream();
                StreamReader sr = new StreamReader(s, Encoding.Default);
                var str = sr.ReadToEnd();
                var response = JsonConvert.DeserializeObject<Response>(str);
                if (response.code == "Success")
                    return response;
            }
            catch (Exception ex) { }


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
