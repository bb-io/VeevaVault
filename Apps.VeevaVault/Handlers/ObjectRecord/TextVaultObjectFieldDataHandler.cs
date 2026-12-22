using Apps.VeevaVault.Constants;
using Apps.VeevaVault.Handlers.ObjectRecord.Base;
using Apps.VeevaVault.Models.Identifiers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.VeevaVault.Handlers.ObjectRecord;

public class TextVaultObjectFieldDataHandler(InvocationContext invocationContext, [ActionParameter] VaultObjectIdentifier objectIdentifier)
    : TypedVaultObjectFieldDataHandler(invocationContext, objectIdentifier, VaultObjectFieldTypes.Text);