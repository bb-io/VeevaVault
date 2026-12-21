using Apps.VeevaVault.Handlers.ObjectRecord.Base;
using Apps.VeevaVault.Models.Entities.VaultObject;
using Apps.VeevaVault.Models.Identifiers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.VeevaVault.Handlers.ObjectRecord;

public class VaultObjectFieldDataHandler(InvocationContext invocationContext, [ActionParameter] VaultObjectIdentifier objectIdentifier)
    : VaultObjectFieldBaseDataHandler(invocationContext, objectIdentifier)
{
    protected override bool IsMatch(VaultObjectField field) => field.IsEditable;
}