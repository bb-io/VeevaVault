using Apps.VeevaVault.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Files;

namespace Apps.VeevaVault.Models.Requests.VaultObjectField;

public class UploadObjectRecordRequest
{
    [Display("File")]
    public FileReference File { get; set; } = null!;
    
    [Display("Vault object name"), DataSource(typeof(VaultObjectDataHandler))]
    public string? VaultObjectName { get; set; }
    
    [Display("Vault object record ID", Description = "Defaults to the record the file was downloaded from")] 
    [DataSource(typeof(VaultObjectRecordDataHandler))]
    public string? VaultObjectRecordId { get; set; }
}