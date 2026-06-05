using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Iyzipay.WinFormsDemo.Helpers;

// Formats API responses as readable JSON for the result text box
public static class JsonDisplayHelper
{
    public static string ToJson(object? obj)
    {
        if (obj is null) return "{}";

        return JsonConvert.SerializeObject(obj, new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            ContractResolver = new CamelCasePropertyNamesContractResolver(),
            NullValueHandling = NullValueHandling.Include
        });
    }
}
