using System.Net.Mime;
using Apps.VeevaVault.Api;
using Apps.VeevaVault.Constants;
using Apps.VeevaVault.Helper;
using Apps.VeevaVault.Models.Entities.Common;
using Apps.VeevaVault.Models.Entities.Document;
using Apps.VeevaVault.Models.Entities.File;
using Apps.VeevaVault.Models.Entities.Job;
using Apps.VeevaVault.Models.Entities.VaultObject;
using Apps.VeevaVault.Models.Entities.Workflow;
using Apps.VeevaVault.Models.Responses.Document.Api;
using Apps.VeevaVault.Models.Responses.VaultObject.Api;
using Apps.VeevaVault.Models.Utility.Wrapper;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Files;
using Blackbird.Applications.SDK.Extensions.FileManagement.Interfaces;
using Blackbird.Applications.Sdk.Utils.Parsers;
using Newtonsoft.Json.Linq;
using RestSharp;

namespace Apps.VeevaVault.Extensions;

public static class VeevaClientExtensions
{
    // https://general.veevavault.dev/vault-api/api-reference/26.2/vault-objects/retrieve-object-metadata/
    public static Task<RetrieveObjectMetadataResponse> GetObjectMetadata(this VeevaClient client, string objectName)
    {
        var request = new VeevaRequest($"metadata/vobjects/{objectName}");
        return client.ExecuteWithErrorHandling<RetrieveObjectMetadataResponse>(request);
    }
    
    public static async Task<JToken?> GetDocumentFieldValue(this VeevaClient client, string documentId, string fieldName)
    {
        var request = new VeevaRequest($"objects/documents/{documentId}");
        var response = await client.ExecuteWithErrorHandling<RetrieveRawDocumentResponse>(request);
        return response.Document.GetFieldValue(fieldName, $"document {documentId}");
    }

    public static async Task<T?> GetDocumentFieldValue<T>(this VeevaClient client, string documentId, string fieldName)
    {
        var value = await client.GetDocumentFieldValue(documentId, fieldName);
        return value.ConvertFieldValue<T>(fieldName, $"document {documentId}");
    }
    
    // https://general.veevavault.dev/vault-api/api-reference/26.2/vault-objects/retrieve-object-record/
    public static async Task<JToken?> GetObjectRecordFieldValue(
        this VeevaClient client,
        string objectName,
        string recordId,
        string fieldName)
    {
        var request = new VeevaRequest($"vobjects/{objectName}/{recordId}");
        var response = await client.ExecuteWithErrorHandling<DataWrapper<JObject>>(request);
        return response.Data.GetFieldValue(fieldName, $"{objectName} record {recordId}");
    }

    public static async Task<T?> GetObjectRecordFieldValue<T>(
        this VeevaClient client,
        string objectName,
        string recordId,
        string fieldName)
    {
        var value = await client.GetObjectRecordFieldValue(objectName, recordId, fieldName);
        return value.ConvertFieldValue<T>(fieldName, $"{objectName} record {recordId}");
    }
    
    // https://general.veevavault.dev/vault-api/api-reference/26.2/workflows/workflow-tasks/retrieve-workflow-task-action-details
    public static async Task<List<ActionVerdict>> GetTaskVerdicts(this VeevaClient client, string taskId)
    {
        string action = await client.GetCompleteActionName(taskId);
        var request = new VeevaRequest($"objects/objectworkflows/tasks/{taskId}/actions/{action}");
        var response = await client.ExecuteWithErrorHandling<DataWrapper<WorkflowTaskActionEntity>>(request);

        return response.Data.Controls.SelectMany(x => x.Verdicts).ToList();
    }
    
    public static Task<string> GetAcceptActionName(this VeevaClient client, string taskId)
    {
        return client.GetAvailableTaskActionName(
            taskId, 
            WorkflowTaskActionName.Accept,
            WorkflowTaskActionName.MultiItemAccept,
            $"Task {taskId} can't be accepted by the connected user. It's not available to them or is already accepted.");
    }

    public static Task<string> GetCompleteActionName(this VeevaClient client, string taskId)
    {
        return client.GetAvailableTaskActionName(
            taskId, 
            WorkflowTaskActionName.Complete,
            WorkflowTaskActionName.MultiItemComplete,
            $"Task {taskId} can't be completed by the connected user. It's not assigned to them or is already completed.");
    }

    // https://general.veevavault.dev/vault-api/api-reference/26.2/workflows/workflow-tasks/retrieve-workflow-task-details/
    public static async Task<WorkflowTaskEntity> GetWorkflowTask(this VeevaClient client, string taskId)
    {
        var request = new VeevaRequest($"objects/objectworkflows/tasks/{taskId}");
        var response = await client.ExecuteWithErrorHandling<DataArrayWrapper<WorkflowTaskEntity>>(request);
        return response.Data.First();
    }
    
    // https://general.veevavault.dev/vault-api/api-reference/26.2/jobs/retrieve-job-status
    public static async Task<JobStatusEntity> WaitForJob(this VeevaClient client, string startedJobId)
    {
        var deadline = DateTime.UtcNow + TimeSpan.FromMinutes(19);
        
        var statusRequest = new VeevaRequest($"services/jobs/{startedJobId}");
        while (true)
        {
            await Task.Delay(TimeSpan.FromSeconds(10));

            var jobData = await client.ExecuteWithErrorHandling<DataWrapper<JobStatusEntity>>(statusRequest);
            if (jobData.Data.Status is "SUCCESS")
                return jobData.Data;

            if (jobData.Data.Status is "ERRORS_ENCOUNTERED" or "CANCELLED" or "MISSING_FILES")
                throw new PluginApplicationException($"Vault job {startedJobId} finished with status {jobData.Data.Status}");

            if (DateTime.UtcNow > deadline)
                throw new PluginApplicationException("Job status check timeout exceeded");
        }
    }
    
    public static async Task<string> UploadToFileStaging(
        this VeevaClient client,
        byte[] fileBytes,
        string fileName)
    {
        string path = $"/{Guid.NewGuid()}_{fileName}";

        var request = new VeevaRequest("services/file_staging/items", Method.Post) { AlwaysMultipartFormData = true }
            .AddParameter("kind", "file")
            .AddParameter("path", path)
            .AddParameter("overwrite", "true")
            .AddFile("file", fileBytes, fileName);

        var response = await client.ExecuteWithErrorHandling<DataWrapper<FileStagingItemEntity>>(request);
        return response.Data.Path;
    }
    
    public static async Task<FileReference> DownloadFile(
        this VeevaClient client,
        RestRequest request,
        IFileManagementClient fileManagementClient)
    {
        var response = await client.ExecuteWithErrorHandling(request);

        string contentType = response.ContentType ?? MediaTypeNames.Application.Octet;
        string fileName = response.GetFilenameFromDisposition();
        var bytes = response.RawBytes ?? throw new PluginApplicationException("Vault returned 0 bytes");

        using var stream = new MemoryStream(bytes);
        return await fileManagementClient.UploadAsync(stream, contentType, fileName);
    }
    
    public static async Task<string> GetDocumentTypeApiName(this VeevaClient client, string documentId)
    {
        var parsedDocumentId = LongParser.Parse(documentId, "Document ID");
        
        string vql = new VqlBuilder("documents", ["TONAME(type__v)"])
            .Where($"id = {parsedDocumentId}")
            .Build();

        var result = await client.Query<DocumentTypeNameEntity>(vql);
        return result.FirstOrDefault()?.Type ?? throw new PluginApplicationException($"Document '{documentId}' was not found");
    }
    
    // https://general.veevavault.dev/vault-api/api-reference/26.2/documents/retrieve-document-fields/retrieve-all-document-fields/
    public static async Task<List<DocumentFieldEntity>> GetAllDocumentFields(this VeevaClient client)
    {
        var request = new VeevaRequest("metadata/objects/documents/properties");
        var response = await client.ExecuteWithErrorHandling<RetrieveAllDocumentFieldsResponse>(request);
        return response.Properties;
    }
    
    public static async Task<DocumentEntity> GetDocument(this VeevaClient client, string documentId)
    {
        var request = new VeevaRequest($"objects/documents/{documentId}");
        var response = await client.ExecuteWithErrorHandling<RetrieveDocumentResponse>(request);
        return response.Document;
    }
    
    public static async Task<VaultObjectRecordEntity> GetObjectRecord(
        this VeevaClient client,
        string objectName,
        string recordId)
    {
        var request = new VeevaRequest($"vobjects/{objectName}/{recordId}");
        var response = await client.ExecuteWithErrorHandling<DataWrapper<VaultObjectRecordEntity>>(request);
        return response.Data;
    }
    
    // https://general.veevavault.dev/vault-api/api-reference/26.2/vault-objects/update-object-records/
    public static async Task<VaultObjectRecordEntity> UpdateObjectRecord(
        this VeevaClient client,
        string objectName,
        string recordId,
        Dictionary<string, object> fields)
    {
        var record = new Dictionary<string, object>(fields) { ["id"] = recordId };
        var request = new VeevaRequest($"vobjects/{objectName}", Method.Put).AddJsonBody(new[] { record });
        var response = await client.ExecuteBulkWithErrorHandling<UpsertObjectRecordResponse>(request);

        string updatedId = response.FirstOrDefault()?.Id ??
                           throw new PluginApplicationException("Vault did not return the updated record ID");
        return await client.GetObjectRecord(objectName, updatedId);
    }
    
    public static async Task<List<long>> GetBinderDocumentIds(this VeevaClient client, string binderId)
    {
        var parsedBinderId = LongParser.Parse(binderId, "Binder ID");

        string vql = new VqlBuilder("binder_node__sys", ["content_id__sys"])
            .Where($"parent_binder_id__sys = {parsedBinderId}")
            .WhereEquals("type__sys", "document__sys")
            .Build();

        var nodes = await client.Query<BinderNodeEntity>(vql);
        return nodes.Select(x => x.ContentId).Distinct().ToList();
    }
    
    public static async Task<List<long>> GetWorkflowStepDocumentIds(this VeevaClient client, string stepName)
    {
        string tasksVql = new VqlBuilder("active_workflow_task__sys", ["id"])
            .WhereEquals("name__sys", stepName)
            .Build();

        var tasks = await client.Query<IdEntity>(tasksVql);
        if (tasks.Count == 0)
            return [];

        string itemsVql = new VqlBuilder("active_workflow_task_item__sys", ["document_id__sys"])
            .WhereContains("task__sys", tasks.Select(x => x.Id))
            .Build();

        var items = await client.Query<WorkflowTaskItemEntity>(itemsVql);
        return items.Select(x => x.DocumentId).Distinct().ToList();
    }

    public static Task<List<T>> Query<T>(this VeevaClient client, string vql, int? maxPages = null)
    {
        var request = new VeevaRequest("query", Method.Post).AddQueryParameter("q", vql);
        return client.PaginateCursor<T>(request, maxPages);
    }
    
    // https://general.veevavault.dev/vault-api/api-reference/26.2/workflows/workflow-tasks/retrieve-workflow-task-actions/
    private static async Task<string> GetAvailableTaskActionName(
        this VeevaClient client, 
        string taskId, 
        string singleItemAction, 
        string multiItemAction, 
        string notAvailableMessage)
    {
        var request = new VeevaRequest($"objects/objectworkflows/tasks/{taskId}/actions");
        var response = await client.ExecuteWithErrorHandling<DataArrayWrapper<WorkflowTaskActionNameEntity>>(request);

        return response.Data.Select(x => x.Name).FirstOrDefault(x => x == singleItemAction || x == multiItemAction) ?? 
               throw new PluginMisconfigurationException(notAvailableMessage);
    }
}