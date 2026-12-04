// Remove style elements from a supplied local HTML DOM and convert the remaining HTML to Markdown.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file if it does not exist
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><style>body {color:red;}</style></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load HTML content from file
            string htmlContent = File.ReadAllText(inputPath);
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Remove all <style> elements from the DOM
            Aspose.Html.Collections.NodeList styleNodes = document.QuerySelectorAll("style") as Aspose.Html.Collections.NodeList;
            if (styleNodes != null)
            {
                for (int i = styleNodes.Length - 1; i >= 0; i--)
                {
                    var styleElement = styleNodes[i] as Aspose.Html.HTMLStyleElement;
                    if (styleElement != null && styleElement.ParentNode != null)
                    {
                        styleElement.ParentNode.RemoveChild(styleElement);
                    }
                }
            }

            // Convert the cleaned HTML to Markdown
            string outputPath = "output.md";
            MarkdownSaveOptions markdownOptions = new MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, markdownOptions, outputPath);

            Console.WriteLine("Style elements removed and HTML converted to Markdown.");
            Console.WriteLine("Markdown saved at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}