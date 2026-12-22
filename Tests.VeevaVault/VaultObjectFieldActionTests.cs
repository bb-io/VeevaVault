using Apps.VeevaVault.Actions;
using Apps.VeevaVault.Models.Identifiers;
using Apps.VeevaVault.Models.Identifiers.ObjectRecord;
using Apps.VeevaVault.Models.Requests.VaultObjectField;
using Blackbird.Applications.Sdk.Common.Files;
using Tests.VeevaVault.Base;

namespace Tests.VeevaVault;

[TestClass]
public class VaultObjectFieldActionTests : TestBase
{
    private VaultObjectFieldActions Actions => new(InvocationContext, FileManager);

    [TestMethod]
    public async Task GetTextFieldValue_ReturnsTextFieldValue()
    {
        // Arrange
        var objectIdentifier = new VaultObjectIdentifier { VaultObjectName = "activity__v" };
        var recordIdentifier = new VaultObjectRecordIdentifier { VaultObjectRecordId = "0AC000000006001" };
        var fieldIdentifier = new TextVaultObjectFieldIdentifier { FieldName = "name__v" };

        // Act
        var result = await Actions.GetTextFieldValue(objectIdentifier, recordIdentifier, fieldIdentifier);

        // Assert
        PrintJsonResult(result);
        Assert.IsNotNull(result.Value);
    }
    
    [TestMethod]
    public async Task GetPicklistFieldValue_ReturnsPicklistFieldValues()
    {
        // Arrange
        var objectIdentifier = new VaultObjectIdentifier { VaultObjectName = "activity__v" };
        var recordIdentifier = new VaultObjectRecordIdentifier { VaultObjectRecordId = "0AC000000006001" };
        var fieldIdentifier = new PicklistVaultObjectFieldIdentifier { FieldName = "status__v" };

        // Act
        var result = await Actions.GetPicklistFieldValues(objectIdentifier, recordIdentifier, fieldIdentifier);

        // Assert
        PrintJsonResult(result);
        Assert.IsNotNull(result.Values);
    }
    
    [TestMethod]
    public async Task GetBooleanFieldValue_ReturnsBooleanFieldValue()
    {
        // Arrange
        var objectIdentifier = new VaultObjectIdentifier { VaultObjectName = "activity__v" };
        var recordIdentifier = new VaultObjectRecordIdentifier { VaultObjectRecordId = "0AC000000006001" };
        var fieldIdentifier = new BooleanVaultObjectFieldIdentifier { FieldName = "complete__v" };

        // Act
        var result = await Actions.GetBooleanFieldValue(objectIdentifier, recordIdentifier, fieldIdentifier);

        // Assert
        PrintJsonResult(result);
        Assert.IsNotNull(result.Value);
    }
    
    [TestMethod]
    public async Task GetDateFieldValue_ReturnsDateFieldValue()
    {
        // Arrange
        var objectIdentifier = new VaultObjectIdentifier { VaultObjectName = "activity__v" };
        var recordIdentifier = new VaultObjectRecordIdentifier { VaultObjectRecordId = "0AC000000006001" };
        var fieldIdentifier = new DateVaultObjectFieldIdentifier { FieldName = "created_date__v" };

        // Act
        var result = await Actions.GetDateFieldValue(objectIdentifier, recordIdentifier, fieldIdentifier);

        // Assert
        PrintJsonResult(result);
    }

    [TestMethod]
    public async Task DownloadObjectRecord_IsSuccess()
    {
        // Arrange
        var objectIdentifier = new VaultObjectIdentifier { VaultObjectName = "test__c" };
        var recordIdentifier = new VaultObjectRecordIdentifier { VaultObjectRecordId = "VCV000000001001" };

        // Act
        var result = await Actions.DownloadObjectRecord(objectIdentifier, recordIdentifier);
        
        // Assert
        Console.WriteLine(result.File.Name);
    }

    [TestMethod]
    public async Task UploadObjectRecord_IsSuccess()
    {
        // Arrange
        var input = new UploadObjectRecordRequest
        {
            File = new FileReference { Name = "fields.html" }
        };

        // Act
        await Actions.UploadObjectRecord(input);
    }
}