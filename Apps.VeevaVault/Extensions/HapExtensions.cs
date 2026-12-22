using Apps.VeevaVault.Constants;
using Blackbird.Applications.Sdk.Common.Exceptions;
using HtmlAgilityPack;

namespace Apps.VeevaVault.Extensions;

public static class HapExtensions
{
    public static HtmlNode AppendElement(this HtmlNode parent, string name)
    {
        var node = parent.OwnerDocument.CreateElement(name);
        parent.AppendChild(node);
        return node;
    }

    public static void AppendMeta(this HtmlNode head, string name, string content)
    {
        var meta = head.AppendElement("meta");
        meta.SetAttributeValue("name", name);
        meta.SetAttributeValue("content", content);
    }
    
    public static string GetMeta(this HtmlDocument document, string name, string? input)
    {
        if (!string.IsNullOrWhiteSpace(input))
            return input;
        
        string? value = document.DocumentNode
            .SelectSingleNode($"//meta[@name='{name}']")?
            .GetAttributeValue("content", string.Empty);

        return string.IsNullOrEmpty(value)
            ? throw new PluginMisconfigurationException($"The file is missing '{name}' metadata. Provide it in the input or include it in the file")
            : value;
    }

    public static bool IsRichText(this HtmlNode node)
    {
        return node
            .GetAttributeValue(HtmlConstants.FieldTypeAttribute, string.Empty)
            .Equals(VaultObjectFieldTypes.RichText, StringComparison.OrdinalIgnoreCase);
    }
}