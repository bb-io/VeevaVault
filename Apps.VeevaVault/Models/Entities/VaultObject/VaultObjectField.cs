using Apps.VeevaVault.Constants;
using Newtonsoft.Json;

namespace Apps.VeevaVault.Models.Entities.VaultObject;

public class VaultObjectField
{
    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("label")]
    public string Label { get; set; } = string.Empty;

    [JsonProperty("editable")]
    public bool IsEditable { get; set; }
    
    [JsonProperty("type")]
    public string Type { get; set; } = string.Empty;

    [JsonProperty("status")]
    public List<string> Status { get; set; } = [];

    public bool IsActive => Status.Count == 0 || Status.Contains("active__v");

    public bool IsTranslatable => VaultObjectFieldTypes.Text.Contains(Type, StringComparer.OrdinalIgnoreCase);
    
    public bool IsRichText => Type.Equals(VaultObjectFieldTypes.RichText, StringComparison.OrdinalIgnoreCase);
}