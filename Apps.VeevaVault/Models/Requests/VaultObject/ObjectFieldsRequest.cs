using Apps.VeevaVault.Handlers.ObjectRecord;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Exceptions;

namespace Apps.VeevaVault.Models.Requests.VaultObject;

public class ObjectFieldsRequest
{
    [Display("Vault object field names"), DataSource(typeof(VaultObjectFieldDataHandler))]
    public List<string>? FieldNames { get; set; }

    [Display("Vault object field values", Description = "Corresponds to the 'Vault object field names' input")]
    public List<string>? FieldValues { get; set; }

    public Dictionary<string, object> ToRecordBody()
    {
        if ((FieldNames?.Count ?? 0) != (FieldValues?.Count ?? 0))
            throw new PluginMisconfigurationException("The number of field names must be the same as the number of field values");

        return FieldNames is null or { Count: 0 }
            ? []
            : FieldNames.Zip(FieldValues!).ToDictionary(x => x.First, x => (object)x.Second);
    }
}