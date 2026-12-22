using Apps.VeevaVault.Handlers.ObjectRecord;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.VeevaVault.Models.Identifiers.ObjectRecord;

public class TextVaultObjectFieldIdentifier
{
    [Display("Text object field name"), DataSource(typeof(TextVaultObjectFieldDataHandler))]
    public string FieldName { get; set; } = string.Empty;
}