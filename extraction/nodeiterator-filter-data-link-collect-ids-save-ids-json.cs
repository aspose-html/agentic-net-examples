// Use a NodeIterator with a filter for data-link elements, collect their ids, and save to ids.json.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;

class DataLinkFilter : Aspose.Html.Dom.Traversal.INodeFilter
{
    public short AcceptNode(Aspose.Html.Dom.Node n)
    {
        if (n.NodeType == Aspose.Html.Dom.Node.ELEMENT_NODE)
        {
            Aspose.Html.Dom.Element el = n as Aspose.Html.Dom.Element;
            if (el != null && el.TagName == "data-link")
            {
                return Aspose.Html.Dom.Traversal.Filters.NodeFilter.FILTER_ACCEPT;
            }
        }
        return Aspose.Html.Dom.Traversal.Filters.NodeFilter.FILTER_SKIP;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with some data-link elements
            string htmlContent = @"
                <html>
                    <body>
                        <div id='d1' data-link='true'>First</div>
                        <data-link id='link1'>Link One</data-link>
                        <section>
                            <data-link id='link2'>Link Two</data-link>
                        </section>
                        <p id='p1'>Paragraph</p>
                    </body>
                </html>";

            // Load HTML document from string
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Create NodeIterator with filter for data-link elements
                Aspose.Html.Dom.Traversal.INodeFilter filter = new DataLinkFilter();
                Aspose.Html.Dom.Traversal.INodeIterator iterator = document.CreateNodeIterator(
                    document,
                    Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ELEMENT,
                    filter);

                List<string> ids = new List<string>();
                Aspose.Html.Dom.Node node = iterator.NextNode();
                while (node != null)
                {
                    Aspose.Html.Dom.Element element = node as Aspose.Html.Dom.Element;
                    if (element != null)
                    {
                        string id = element.GetAttribute("id");
                        if (!string.IsNullOrEmpty(id))
                        {
                            ids.Add(id);
                        }
                    }
                    node = iterator.NextNode();
                }

                // Serialize IDs to JSON and save to file
                string json = System.Text.Json.JsonSerializer.Serialize(ids, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                string outputPath = "ids.json";
                System.IO.File.WriteAllText(outputPath, json);
                Console.WriteLine($"Collected {ids.Count} IDs and saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}