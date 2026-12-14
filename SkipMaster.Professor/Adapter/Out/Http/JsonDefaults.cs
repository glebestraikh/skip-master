using System.Text.Json;
using System.Text.Json.Serialization;

namespace SkipMaster.Professor.Adapter.Out.Http;

public static class JsonDefaults
{
    public static JsonSerializerOptions Options { get; } = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };
}
