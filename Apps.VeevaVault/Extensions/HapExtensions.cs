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
}