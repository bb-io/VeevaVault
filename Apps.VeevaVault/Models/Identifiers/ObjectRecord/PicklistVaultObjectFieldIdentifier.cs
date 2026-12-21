using Apps.VeevaVault.Handlers.ObjectRecord;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.VeevaVault.Models.Identifiers.ObjectRecord;

public class PicklistVaultObjectFieldIdentifier
{
    [Display("Picklist object field name"), DataSource(typeof(PicklistVaultObjectFieldDataHandler))]
    public string FieldName { get; set; } = string.Empty;
}