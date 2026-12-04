// Serialize the DOM tree to a JSON representation for efficient client‑side processing.

using System;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;
using System.Text.Json.Nodes;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><div id='d1'>Hello <span>World</span></div><p>Paragraph</p></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank"))
            {
                // Select all element and text nodes
                Aspose.Html.Dom.XPath.IXPathResult result = document.Evaluate("//*|//text()", document, null, Aspose.Html.Dom.XPath.XPathResultType.Any, null);
                JsonArray jsonArray = new JsonArray();

                for (Aspose.Html.Dom.Node node; (node = result.IterateNext()) != null;)
                {
                    JsonObject obj = new JsonObject();
                    obj["nodeType"] = node.NodeType;
                    obj["nodeName"] = node.NodeName;
                    obj["textContent"] = node.TextContent ?? "";
                    jsonArray.Add(obj);
                }

                string json = jsonArray.ToJsonString();
                Console.WriteLine(json);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}