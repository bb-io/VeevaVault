using Apps.VeevaVault.Handlers.ObjectRecord;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.VeevaVault.Models.Identifiers.ObjectRecord;

public class BooleanVaultObjectFieldIdentifier
{
    [Display("Boolean object field name"), DataSource(typeof(BooleanVaultObjectFieldDataHandler))]
    public string FieldName { get; set; } = string.Empty;
}