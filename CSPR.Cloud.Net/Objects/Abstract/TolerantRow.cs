using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.IO;

namespace CSPR.Cloud.Net.Objects.Abstract
{
    /// <summary>
    /// Converts one detached row from its JSON text, so it is read exactly as in a strict response:
    /// strings keep their text, and dates inside raw JSON members still arrive as dates.
    /// </summary>
    internal static class TolerantRow
    {
        public static T Read<T>(JToken row, JsonSerializer serializer)
        {
            using (var reader = new JsonTextReader(new StringReader(row.ToString(Formatting.None))))
            {
                return serializer.Deserialize<T>(reader);
            }
        }
    }
}
