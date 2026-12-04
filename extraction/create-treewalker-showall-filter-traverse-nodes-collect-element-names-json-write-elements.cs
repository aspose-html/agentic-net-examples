// Create a TreeWalker with ShowAll filter, traverse nodes, collect element names into JSON, and write to elements.json.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><div><p>Hello</p><span>World</span></div></body></html>";
            using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
            {
                ITreeWalker walker = document.CreateTreeWalker(
                    document,
                    Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ALL,
                    null);

                List<string> elementNames = new List<string>();
                Node node;
                while ((node = walker.NextNode()) != null)
                {
                    if (node.NodeType == Node.ELEMENT_NODE)
                    {
                        elementNames.Add(node.LocalName);
                    }
                }

                string json = JsonSerializer.Serialize(elementNames, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText("elements.json", json);
                Console.WriteLine("Element names have been written to elements.json");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}