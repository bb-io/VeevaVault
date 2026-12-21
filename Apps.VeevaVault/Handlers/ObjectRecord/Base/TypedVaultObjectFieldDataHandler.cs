using Apps.VeevaVault.Models.Entities.VaultObject;
using Apps.VeevaVault.Models.Identifiers;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.VeevaVault.Handlers.ObjectRecord.Base;

public abstract class TypedVaultObjectFieldDataHandler(
    InvocationContext invocationContext,
    VaultObjectIdentifier objectIdentifier,
    params string[] fieldTypes) : VaultObjectFieldBaseDataHandler(invocationContext, objectIdentifier)
{
    protected override bool IsMatch(VaultObjectField field) => fieldTypes.Contains(field.Type, StringComparer.OrdinalIgnoreCase);
}