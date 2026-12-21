using Apps.VeevaVault.Actions;
using Apps.VeevaVault.Models.Identifiers;
using Apps.VeevaVault.Models.Requests.VaultObject;
using Tests.VeevaVault.Base;

namespace Tests.VeevaVault;

[TestClass]
public class VaultObjectActionTests : TestBase
{
    [TestMethod]
    public async Task SearchObjectRecords_ReturnsRecords()
    {
        // Arrange
        var actions = new VaultObjectActions(InvocationContext);
        var objectIdentifier = new VaultObjectIdentifier { VaultObjectName = "activity__v" };
        var searchInput = new SearchObjectRecordsRequest { NameContains = "" };

        // Act
        var result = await actions.SearchObjectRecords(objectIdentifier, searchInput);

        // Assert
        Assert.IsNotNull(result);
        PrintJsonResult(result);
    }
    
    [TestMethod]
    public async Task GetObjectRecord_ReturnsRecord()
    {
        // Arrange
        var actions = new VaultObjectActions(InvocationContext);
        var objectIdentifier = new VaultObjectIdentifier { VaultObjectName = "activity__v" };
        var recordIdentifier = new VaultObjectRecordIdentifier { VaultObjectRecordId = "0AC000000002002" };

        // Act
        var result = await actions.GetObjectRecord(objectIdentifier, recordIdentifier);

        // Assert
        Assert.IsNotNull(result);
        PrintJsonResult(result);
    }
    
    [TestMethod]
    public async Task CreateObjectRecord_ReturnsCreatedRecord()
    {
        // Arrange
        var actions = new VaultObjectActions(InvocationContext);
        var objectIdentifier = new VaultObjectIdentifier { VaultObjectName = "product__v" };
        var createInput = new CreateObjectRecordRequest { Name = "test object record2" };
        var fieldsInput = new ObjectFieldsRequest
        {
            FieldNames =  ["description__v", "link__sys"],
            FieldValues = ["this is my test description", "https://google.com"],
        };

        // Act
        var result = await actions.CreateObjectRecord(objectIdentifier, createInput, fieldsInput);

        // Assert
        Assert.IsNotNull(result);
        PrintJsonResult(result);
    }
    
    [TestMethod]
    public async Task UpdateObjectRecord_ReturnsUpdatedRecord()
    {
        // Arrange
        var actions = new VaultObjectActions(InvocationContext);
        var objectIdentifier = new VaultObjectIdentifier { VaultObjectName = "product__v" };
        var recordIdentifier = new VaultObjectRecordIdentifier { VaultObjectRecordId = "00P000000005001" };
        var updateInput = new ObjectFieldsRequest
        {
            FieldNames =  ["name__v"],
            FieldValues = ["updated test product"],
        };

        // Act
        var result = await actions.UpdateObjectRecord(objectIdentifier, recordIdentifier, updateInput);

        // Assert
        Assert.IsNotNull(result);
        PrintJsonResult(result);
    }
}
