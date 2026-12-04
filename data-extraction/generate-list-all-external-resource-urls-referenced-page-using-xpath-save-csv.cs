// Generate a list of all external resource URLs referenced in a page using XPath and save to CSV.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths
            string inputHtml = "input.html";
            string outputHtml = "output.html";
            string resourceDirectory = "resources";
            string csvPath = "resources.csv";

            // Ensure sample input exists
            if (!File.Exists(inputHtml))
            {
                File.WriteAllText(inputHtml,
                    "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body>" +
                    "<img src=\"image.png\"/><script src=\"script.js\"></script></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtml);

            // Custom resource handler to capture resources
            MyResourceHandler resourceHandler = new MyResourceHandler(resourceDirectory);

            // Save the document while capturing resources
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            document.Save(resourceHandler, options);

            // XPath to select external resource URLs
            string xpath = "//img/@src | //link[@rel='stylesheet']/@href | //script/@src";
            Aspose.Html.Dom.XPath.IXPathResult xpathResult = ((Aspose.Html.Dom.Document)document).Evaluate(
                xpath,
                null,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            // Write CSV with Type, URL, and LocalPath
            using (StreamWriter csvWriter = new StreamWriter(csvPath, false))
            {
                csvWriter.WriteLine("Type,URL,LocalPath");
                Aspose.Html.Dom.Node node = xpathResult.IterateNext();
                while (node != null)
                {
                    string url = node.NodeValue?.ToString() ?? string.Empty;

                    // Find the corresponding captured resource
                    Aspose.Html.Saving.Resource matched = null;
                    foreach (Aspose.Html.Saving.Resource res in resourceHandler.Resources)
                    {
                        if (res.OriginalUrl != null && res.OriginalUrl.Href == url)
                        {
                            matched = res;
                            break;
                        }
                    }

                    string type = matched?.MimeType != null ? matched.MimeType.ToString() : "unknown";
                    string localPath = matched?.OutputUrl != null ? matched.OutputUrl.Href : string.Empty;

                    csvWriter.WriteLine($"{type},{url},{localPath}");
                    node = xpathResult.IterateNext();
                }
            }

            // Save the final HTML document
            document.Save(outputHtml);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

// Custom resource handler that records each resource
class MyResourceHandler : Aspose.Html.Saving.ResourceHandlers.FileSystemResourceHandler
{
    public List<Aspose.Html.Saving.Resource> Resources = new List<Aspose.Html.Saving.Resource>();

    public MyResourceHandler(string directory) : base(directory) { }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        Resources.Add(resource);
        base.HandleResource(resource, context);
    }
}