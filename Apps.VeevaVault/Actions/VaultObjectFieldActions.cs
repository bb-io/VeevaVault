using System.Text;
using Apps.VeevaVault.Api;
using Apps.VeevaVault.Extensions;
using Apps.VeevaVault.Helper;
using Apps.VeevaVault.Models.Identifiers;
using Apps.VeevaVault.Models.Identifiers.ObjectRecord;
using Apps.VeevaVault.Models.Responses;
using Apps.VeevaVault.Models.Responses.Field;
using Apps.VeevaVault.Models.Utility.Wrapper;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.SDK.Extensions.FileManagement.Interfaces;
using Newtonsoft.Json.Linq;

namespace Apps.VeevaVault.Actions;

[ActionList("Vault object fields")]
public class VaultObjectFieldActions(InvocationContext invocationContext, IFileManagementClient fileManagementClient) 
    : VeevaVaultInvocable(invocationContext)
{
    [Action("Get object record text field value", Description = "Get a value of a text field for a specific object record")]
    public async Task<GetTextFieldValueResponse> GetTextFieldValue(
        [ActionParameter] VaultObjectIdentifier objectIdentifier,
        [ActionParameter] VaultObjectRecordIdentifier recordIdentifier,
        [ActionParameter] TextVaultObjectFieldIdentifier fieldIdentifier)
    {
        var value = await Client.GetObjectRecordFieldValue(
            objectIdentifier.VaultObjectName,
            recordIdentifier.VaultObjectRecordId,
            fieldIdentifier.FieldName);
        
        return new(value?.ToString());
    }

    [Action("Get object record number field value", Description = "Get a value of a number field for a specific object record")]
    public async Task<GetNumberFieldValueResponse> GetNumberFieldValue(
        [ActionParameter] VaultObjectIdentifier objectIdentifier,
        [ActionParameter] VaultObjectRecordIdentifier recordIdentifier,
        [ActionParameter] NumberVaultObjectFieldIdentifier fieldIdentifier)
    {
        var value = await Client.GetObjectRecordFieldValue<decimal?>(
            objectIdentifier.VaultObjectName, 
            recordIdentifier.VaultObjectRecordId,
            fieldIdentifier.FieldName);
        
        return new(value);
    }

    [Action("Get object record boolean field value", Description = "Get a value of a boolean field for a specific object record")]
    public async Task<GetBooleanFieldValueResponse> GetBooleanFieldValue(
        [ActionParameter] VaultObjectIdentifier objectIdentifier,
        [ActionParameter] VaultObjectRecordIdentifier recordIdentifier,
        [ActionParameter] BooleanVaultObjectFieldIdentifier fieldIdentifier)
    {
        var value = await Client.GetObjectRecordFieldValue<bool?>(
            objectIdentifier.VaultObjectName, 
            recordIdentifier.VaultObjectRecordId,
            fieldIdentifier.FieldName);
        
        return new(value);
    }

    [Action("Get object record date field value", Description = "Get a value of a date field for a specific object record")]
    public async Task<GetDateFieldValueResponse> GetDateFieldValue(
        [ActionParameter] VaultObjectIdentifier objectIdentifier,
        [ActionParameter] VaultObjectRecordIdentifier recordIdentifier,
        [ActionParameter] DateVaultObjectFieldIdentifier fieldIdentifier)
    {
        var value = await Client.GetObjectRecordFieldValue<DateTime?>(
            objectIdentifier.VaultObjectName, 
            recordIdentifier.VaultObjectRecordId,
            fieldIdentifier.FieldName);
        
        return new(value);
    }

    [Action("Get object record picklist field values", Description = "Get selected values of a picklist field for a specific object record")]
    public async Task<GetPicklistFieldValuesResponse> GetPicklistFieldValues(
        [ActionParameter] VaultObjectIdentifier objectIdentifier,
        [ActionParameter] VaultObjectRecordIdentifier recordIdentifier,
        [ActionParameter] PicklistVaultObjectFieldIdentifier fieldIdentifier)
    {
        var value = await Client.GetObjectRecordFieldValue<List<string>>(
            objectIdentifier.VaultObjectName, 
            recordIdentifier.VaultObjectRecordId,
            fieldIdentifier.FieldName);
        
        return new(value ?? []);
    }

    [Action("Download object record", Description = "Download editable and translatable fields of a specific object record")]
    public async Task<FileResponse> DownloadObjectRecord(
        [ActionParameter] VaultObjectIdentifier objectIdentifier,
        [ActionParameter] VaultObjectRecordIdentifier recordIdentifier)
    {
        string objectName = objectIdentifier.VaultObjectName;
        string recordId = recordIdentifier.VaultObjectRecordId;
        
        var request = new VeevaRequest($"vobjects/{objectName}/{recordId}");
        var recordResponse = await Client.ExecuteWithErrorHandling<DataWrapper<JObject>>(request);
        
        var objectMetadata = await Client.GetObjectMetadata(objectName);
        var processableFields = objectMetadata.Object.Fields
            .Where(x => x.IsActive && x.IsEditable && x.IsTranslatable)
            .ToList();

        string html = VaultObjectHtmlConverter.ToHtml(objectName, recordId, recordResponse.Data, processableFields);
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(html));

        var file = await fileManagementClient.UploadAsync(stream, "text/html", $"{objectName}_{recordId}.html");
        return new(file);
    }
}