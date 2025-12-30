using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace RemotelyOS7.Core
{
    public class HeaderParser
    {
        public static bool TryParse(IDataPacket packet, out Header header)
        {
            header = new Header();
            var jsonText = Encoding.UTF8.GetString(packet.Buffer);

            var node = JsonNode.Parse(jsonText)?.AsObject();
            if (node != null)
            {
                foreach (var kv in node)
                {
                    header[kv.Key] = kv.Value?.ToString();
                }
                return true;
            }

            //var jsonReader = JsonConvert.DeserializeObject(jsonText) as JObject;
            //if (jsonReader is { })
            //{
            //    foreach (var kv in jsonReader.Properties())
            //    {
            //        header[kv.Name] = kv.Value.ToString();
            //    }
            //    return true;
            //}
            else
            {
                return false;
            }
        }
    }
}
