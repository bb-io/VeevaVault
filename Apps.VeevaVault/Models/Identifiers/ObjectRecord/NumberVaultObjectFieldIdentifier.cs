using Apps.VeevaVault.Handlers.ObjectRecord;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.VeevaVault.Models.Identifiers.ObjectRecord;

public class NumberVaultObjectFieldIdentifier
{
    [Display("Number object field name"), DataSource(typeof(NumberVaultObjectFieldDataHandler))]
    public string FieldName { get; set; } = string.Empty;
}