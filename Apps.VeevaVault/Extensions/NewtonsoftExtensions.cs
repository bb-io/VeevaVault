using Blackbird.Applications.Sdk.Common.Exceptions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Apps.VeevaVault.Extensions;

public static class NewtonsoftExtensions
{
    public static JToken? GetFieldValue(this JObject source, string fieldName, string ownerName)
    {
        if (!source.TryGetValue(fieldName, out var value))
            throw new PluginMisconfigurationException($"Field '{fieldName}' was not found on {ownerName}");

        return value.Type == JTokenType.Null ? null : value;
    }

    public static T? ConvertFieldValue<T>(this JToken? value, string fieldName, string ownerName)
    {
        try
        {
            return value is null ? default : value.ToObject<T>();
        }
        catch (Exception ex) when (ex is JsonException or FormatException or InvalidCastException or ArgumentException)
        {
            throw new PluginMisconfigurationException(
                $"Field '{fieldName}' on {ownerName} has value {value!.ToString(Formatting.None)} " +
                $"that can't be read by this action. Make sure the field type matches the action");
        }
    }
}