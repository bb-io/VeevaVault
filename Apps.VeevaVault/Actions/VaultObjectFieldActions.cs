using Apps.VeevaVault.Extensions;
using Apps.VeevaVault.Models.Identifiers;
using Apps.VeevaVault.Models.Identifiers.ObjectRecord;
using Apps.VeevaVault.Models.Responses.Field;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.VeevaVault.Actions;

[ActionList("Vault object fields")]
public class VaultObjectFieldActions(InvocationContext invocationContext) : VeevaVaultInvocable(invocationContext)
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
}