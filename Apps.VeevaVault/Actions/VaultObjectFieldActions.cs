using System.Text;
using Apps.VeevaVault.Api;
using Apps.VeevaVault.Extensions;
using Apps.VeevaVault.Helper.Html;
using Apps.VeevaVault.Models.Identifiers;
using Apps.VeevaVault.Models.Identifiers.ObjectRecord;
using Apps.VeevaVault.Models.Requests.VaultObjectField;
using Apps.VeevaVault.Models.Responses;
using Apps.VeevaVault.Models.Responses.Field;
using Apps.VeevaVault.Models.Utility.Wrapper;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.SDK.Extensions.FileManagement.Interfaces;
using Blackbird.Filters.Transformations;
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

    [Action("Upload object record", Description = "Update text fields of an object record from a file")]
    public async Task UploadObjectRecord([ActionParameter] UploadObjectRecordRequest input)
    {
        await using var fileStream = await fileManagementClient.DownloadAsync(input.File);
        var target = Transformation.Load(fileStream, input.File.Name).Target();
        if (!target.Success)
            throw new PluginMisconfigurationException($"Can't read the file: {target.Error}");

        using var reader = new StreamReader(target.Value.ToStream());
        string targetContent = await reader.ReadToEndAsync();
        
        var content = VaultObjectHtmlConverter.FromHtml(targetContent, input.VaultObjectName, input.VaultObjectRecordId);
        if (content.Fields.Count == 0)
            throw new PluginMisconfigurationException("The file doesn't contain any object fields to update");

        await Client.UpdateObjectRecord(content.ObjectName, content.RecordId, content.Fields);
    }
}