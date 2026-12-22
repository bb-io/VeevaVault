using Apps.VeevaVault.Handlers.ObjectRecord;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.VeevaVault.Models.Identifiers.ObjectRecord;

public class DateVaultObjectFieldIdentifier
{
    [Display("Date object field name"), DataSource(typeof(DateVaultObjectFieldDataHandler))]
    public string FieldName { get; set; } = string.Empty;
}