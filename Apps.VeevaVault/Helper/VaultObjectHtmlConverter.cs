using Apps.VeevaVault.Extensions;
using Apps.VeevaVault.Models.Entities.VaultObject;
using HtmlAgilityPack;
using Newtonsoft.Json.Linq;

namespace Apps.VeevaVault.Helper;

public static class VaultObjectHtmlConverter
{
    private const string ObjectNameMeta = "veeva-object-name";
    private const string RecordIdMeta = "veeva-record-id";
    private const string FieldTypeAttribute = "data-veeva-field-type";
    private const string FieldNameAttribute = "data-veeva-field-name";
    
    public static string ToHtml(string objectName, string recordId, JObject record, IEnumerable<VaultObjectField> fields)
    {
        var document = new HtmlDocument();
        var html = document.DocumentNode.AppendElement("html");

        var head = html.AppendElement("head");
        head.AppendElement("meta").SetAttributeValue("charset", "utf-8");
        head.AppendMeta(ObjectNameMeta, objectName);
        head.AppendMeta(RecordIdMeta, recordId);

        var body = html.AppendElement("body");
        foreach (var field in fields)
        {
            string? value = record[field.Name]?.Type is null or JTokenType.Null ? null : record[field.Name]!.ToString();
            if (string.IsNullOrWhiteSpace(value))
                continue;

            var div = body.AppendElement("div");
            div.SetAttributeValue("data-blackbird-key", field.Name);
            div.SetAttributeValue(FieldNameAttribute, field.Name);
            div.SetAttributeValue(FieldTypeAttribute, field.Type);

            if (field.IsRichText)
                div.InnerHtml = value;
            else
                div.AppendChild(document.CreateTextNode(HtmlDocument.HtmlEncode(value)));
        }

        return document.DocumentNode.OuterHtml;
    }
}