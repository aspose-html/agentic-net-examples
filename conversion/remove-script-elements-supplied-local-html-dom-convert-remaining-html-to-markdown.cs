// Remove script elements from a supplied local HTML DOM and convert the remaining HTML to Markdown.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths
            string inputPath = "input.html";
            string outputPath = "output.md";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1><script>alert('test');</script></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all script elements
            Aspose.Html.Collections.HTMLCollection scripts = document.GetElementsByTagName("script");

            // Iterate backwards and remove each script element safely
            for (int i = scripts.Length - 1; i >= 0; i--)
            {
                Aspose.Html.Dom.Element script = scripts[i];
                if (script.ParentNode != null)
                {
                    script.ParentNode.RemoveChild(script);
                }
            }

            // Convert the cleaned HTML to Markdown
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed. Markdown saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}