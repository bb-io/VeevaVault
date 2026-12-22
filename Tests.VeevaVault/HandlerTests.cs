using Apps.VeevaVault.Handlers;
using Apps.VeevaVault.Handlers.DocumentField;
using Apps.VeevaVault.Handlers.ObjectRecord;
using Apps.VeevaVault.Models.Identifiers;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Tests.VeevaVault.Base;

namespace Tests.VeevaVault;

[TestClass]
public class HandlerTests : TestBase
{
    [TestMethod]
    public async Task VaultObjectDataHandler_ReturnsObjects()
    {
        // Arrange
        var handler = new VaultObjectDataHandler(InvocationContext);

        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);

        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task VaultObjectRecordDataHandler_ReturnsObjectRecords()
    {
        // Arrange
        var objectIdentifier = new VaultObjectIdentifier { VaultObjectName = "activity__v" };
        var handler = new VaultObjectRecordDataHandler(InvocationContext, objectIdentifier);

        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);

        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task VaultObjectFieldDataHandler_ReturnsObjectFields()
    {
        // Arrange
        var objectIdentifier = new VaultObjectIdentifier { VaultObjectName = "activity__v" };
        var handler = new VaultObjectFieldDataHandler(InvocationContext, objectIdentifier);

        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);

        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task BooleanVaultObjectFieldDataHandler_ReturnsBooleanFields()
    {
        // Arrange
        var objectIdentifier = new VaultObjectIdentifier { VaultObjectName = "activity__v" };
        var handler = new BooleanVaultObjectFieldDataHandler(InvocationContext, objectIdentifier);

        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);

        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task DateVaultObjectFieldDataHandler_ReturnsDateFields()
    {
        // Arrange
        var objectIdentifier = new VaultObjectIdentifier { VaultObjectName = "activity__v" };
        var handler = new DateVaultObjectFieldDataHandler(InvocationContext, objectIdentifier);

        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);

        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task NumberVaultObjectFieldDataHandler_ReturnsNumberFields()
    {
        // Arrange
        var objectIdentifier = new VaultObjectIdentifier { VaultObjectName = "activity__v" };
        var handler = new NumberVaultObjectFieldDataHandler(InvocationContext, objectIdentifier);

        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);

        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task PicklistVaultObjectFieldDataHandler_ReturnsPicklistFields()
    {
        // Arrange
        var objectIdentifier = new VaultObjectIdentifier { VaultObjectName = "activity__v" };
        var handler = new PicklistVaultObjectFieldDataHandler(InvocationContext, objectIdentifier);

        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);

        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task TextVaultObjectFieldDataHandler_ReturnsTextFields()
    {
        // Arrange
        var objectIdentifier = new VaultObjectIdentifier { VaultObjectName = "activity__v" };
        var handler = new TextVaultObjectFieldDataHandler(InvocationContext, objectIdentifier);

        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);

        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task DocumentTypeDataHandler_ReturnsDocuments()
    {
        // Arrange
        var handler = new DocumentTypeDataHandler(InvocationContext);

        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);

        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task BinderDataHandler_ReturnsBinders()
    {
        // Arrange
        var handler = new BinderDataHandler(InvocationContext);

        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);

        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task WorkflowStepNameDataHandler_ReturnsWorkflowStepNames()
    {
        // Arrange
        var handler = new WorkflowStepNameDataHandler(InvocationContext);

        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);

        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task DocumentDataHandler_ReturnsDocuments()
    {
        // Arrange
        var handler = new DocumentDataHandler(InvocationContext);

        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);

        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task UpdateDocumentFieldDataHandler_ReturnsEditableFields()
    {
        // Arrange
        var documentIdentifier = new DocumentIdentifier { DocumentId = "2504" };
        var handler = new UpdateDocumentFieldDataHandler(InvocationContext, documentIdentifier);
    
        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);
    
        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task TextDocumentFieldDataHandler_ReturnsStringFields()
    {
        // Arrange
        var documentIdentifier = new DocumentIdentifier { DocumentId = "2504" };
        var handler = new TextDocumentFieldDataHandler(InvocationContext, documentIdentifier);
    
        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);
    
        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task NumberDocumentFieldDataHandler_ReturnsNumberFields()
    {
        // Arrange
        var documentIdentifier = new DocumentIdentifier { DocumentId = "2504" };
        var handler = new NumberDocumentFieldDataHandler(InvocationContext, documentIdentifier);
    
        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);
    
        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task BooleanDocumentFieldDataHandler_ReturnsBooleanFields()
    {
        // Arrange
        var documentIdentifier = new DocumentIdentifier { DocumentId = "2504" };
        var handler = new BooleanDocumentFieldDataHandler(InvocationContext, documentIdentifier);

        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);

        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public async Task DateDocumentFieldDataHandler_ReturnsDateFields()
    {
        // Arrange
        var documentIdentifier = new DocumentIdentifier { DocumentId = "2504" };
        var handler = new DateDocumentFieldDataHandler(InvocationContext, documentIdentifier);

        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);

        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public async Task PicklistDocumentFieldDataHandler_ReturnsPicklistFields()
    {
        // Arrange
        var documentIdentifier = new DocumentIdentifier { DocumentId = "2504" };
        var handler = new PicklistDocumentFieldDataHandler(InvocationContext, documentIdentifier);

        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);

        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public async Task DocumentFieldDataHandler_ReturnsDocumentFields()
    {
        // Arrange
        var handler = new DocumentFieldDataHandler(InvocationContext);

        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);

        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task DocumentAttachmentDataHandler_ReturnsAttachments()
    {
        // Arrange
        var documentIdentifier = new DocumentIdentifier { DocumentId = "2504" };
        var handler = new DocumentAttachmentDataHandler(InvocationContext, documentIdentifier);
    
        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);
    
        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task DocumentVersionDataHandler_ReturnsVersions()
    {
        // Arrange
        var documentIdentifier = new DocumentIdentifier { DocumentId = "2504" };
        var handler = new DocumentVersionDataHandler(InvocationContext, documentIdentifier);
    
        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);
    
        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task DocumentTypeLifecycleDataHandler_ReturnsLifecycles()
    {
        // Arrange
        var documentTypeIdentifier = new DocumentTypeIdentifier { DocumentType = "publication__c" };
        var handler = new DocumentTypeLifecycleDataHandler(InvocationContext, documentTypeIdentifier);
    
        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);
    
        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task DocumentSubtypeDataHandler_ReturnsSubtypes()
    {
        // Arrange
        var documentTypeIdentifier = new DocumentTypeIdentifier { DocumentType = "publication__c" };
        var handler = new DocumentSubtypeDataHandler(InvocationContext, documentTypeIdentifier);
    
        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);
    
        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task DocumentRelationshipDataHandler_ReturnsRelationships()
    {
        // Arrange
        var documentIdentifier = new DocumentIdentifier { DocumentId = "2504" };
        var handler = new DocumentRelationshipDataHandler(InvocationContext, documentIdentifier);
    
        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);
    
        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task DocumentUserActionDataHandler_ReturnsUserActions()
    {
        // Arrange
        var documentIdentifier = new DocumentIdentifier { DocumentId = "2802" };
        var documentVersionIdentifier = new DocumentVersionIdentifier { DocumentVersion = "0.1" };
        var handler = new DocumentUserActionDataHandler(InvocationContext, documentIdentifier, documentVersionIdentifier);
    
        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);
    
        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task LanguageDataHandler_ReturnsLanguages()
    {
        // Arrange
        var handler = new LanguageDataHandler(InvocationContext);
    
        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "ukr" }, CancellationToken.None);
    
        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task UserDataHandler_ReturnsUsers()
    {
        // Arrange
        var handler = new UserDataHandler(InvocationContext);
    
        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);
    
        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task WorkflowTaskDataHandler_ReturnsTasks()
    {
        // Arrange
        var handler = new WorkflowTaskDataHandler(InvocationContext);
    
        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);
    
        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
    
    [TestMethod]
    public async Task VerdictDataHandler_ReturnsVerdicts()
    {
        // Arrange
        var taskId = new WorkflowTaskIdentifier { TaskId = "1101" };
        var handler = new VerdictDataHandler(InvocationContext, taskId);
    
        // Act
        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "" }, CancellationToken.None);
    
        // Assert
        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }
}
