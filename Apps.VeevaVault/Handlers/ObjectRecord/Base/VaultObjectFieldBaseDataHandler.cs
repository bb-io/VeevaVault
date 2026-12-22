using Apps.VeevaVault.Extensions;
using Apps.VeevaVault.Models.Entities.VaultObject;
using Apps.VeevaVault.Models.Identifiers;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.VeevaVault.Handlers.ObjectRecord.Base;

public abstract class VaultObjectFieldBaseDataHandler : VeevaVaultInvocable, IAsyncDataSourceItemHandler
{
    private readonly string _objectName;

    protected VaultObjectFieldBaseDataHandler(InvocationContext invocationContext, VaultObjectIdentifier objectIdentifier)
        : base(invocationContext)
    {
        if (string.IsNullOrEmpty(objectIdentifier.VaultObjectName))
            throw new PluginMisconfigurationException("Please specify vault object name first");

        _objectName = objectIdentifier.VaultObjectName;
    }

    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context, CancellationToken ct)
    {
        var response = await Client.GetObjectMetadata(_objectName);

        return response.Object.Fields
            .Where(x => x.IsActive && IsMatch(x))
            .Where(x => x.Label.MatchesSearch(context.SearchString) || x.Name.MatchesSearch(context.SearchString))
            .Select(x => new DataSourceItem(x.Name, x.Label))
            .ToList();
    }

    protected abstract bool IsMatch(VaultObjectField field);
}