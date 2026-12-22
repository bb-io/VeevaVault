using Apps.VeevaVault.Constants;
using Apps.VeevaVault.Extensions;
using Apps.VeevaVault.Models.Entities.VaultObject;
using Blackbird.Applications.Sdk.Common.Exceptions;
using HtmlAgilityPack;
using Newtonsoft.Json.Linq;

namespace Apps.VeevaVault.Helper.Html;

public static class VaultObjectHtmlConverter
{
    public static string ToHtml(string objectName, string recordId, JObject record, IEnumerable<VaultObjectField> fields)
    {
        var document = new HtmlDocument();
        var html = document.DocumentNode.AppendElement("html");

        var head = html.AppendElement("head");
        head.AppendElement("meta").SetAttributeValue("charset", "utf-8");
        head.AppendMeta(HtmlConstants.ObjectNameMeta, objectName);
        head.AppendMeta(HtmlConstants.RecordIdMeta, recordId);

        var body = html.AppendElement("body");
        foreach (var field in fields)
        {
            string? value = record[field.Name]?.Type is null or JTokenType.Null ? null : record[field.Name]!.ToString();
            if (string.IsNullOrWhiteSpace(value))
                continue;

            var div = body.AppendElement("div");
            div.SetAttributeValue("data-blackbird-key", field.Name);
            div.SetAttributeValue(HtmlConstants.FieldNameAttribute, field.Name);
            div.SetAttributeValue(HtmlConstants.FieldTypeAttribute, field.Type);

            if (field.IsRichText)
                div.InnerHtml = value;
            else
                div.AppendChild(document.CreateTextNode(HtmlDocument.HtmlEncode(value)));
        }

        return document.DocumentNode.OuterHtml;
    }
    
    public static VaultObjectHtmlContent FromHtml(string html, string? objectName = null, string? recordId = null)
    {
        var document = new HtmlDocument();
        document.LoadHtml(html);

        var fields = document.DocumentNode
                         .SelectNodes($"//*[@{HtmlConstants.FieldNameAttribute}]")?
                         .ToDictionary(
                             x => x.GetAttributeValue(HtmlConstants.FieldNameAttribute, string.Empty),
                             x => (object)(x.IsRichText() ? x.InnerHtml.Trim() : HtmlEntity.DeEntitize(x.InnerText)!.Trim()))
                     ?? [];

        return new(
            document.GetMeta(HtmlConstants.ObjectNameMeta, objectName),
            document.GetMeta(HtmlConstants.RecordIdMeta, recordId),
            fields);
    }
}