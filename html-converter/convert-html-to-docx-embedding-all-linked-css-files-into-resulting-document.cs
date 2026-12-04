// Convert HTML to DOCX while embedding all linked CSS files into the resulting document.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare directories and file paths
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            Directory.CreateDirectory(dataDir);
            string cssPath = Path.Combine(dataDir, "style.css");
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.docx");

            // Create a sample CSS file
            string cssContent = "body { font-family: Arial; color: blue; }";
            File.WriteAllText(cssPath, cssContent);

            // Sample HTML that references the CSS file
            string htmlContent = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body><h1>Hello World</h1><p>This is a test.</p></body></html>";

            // Load HTML document from inline content; set base URI to the data directory
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, dataDir + Path.DirectorySeparatorChar);

            // Embed linked CSS files into the document
            var linkNodes = document.QuerySelectorAll("link[rel='stylesheet']");
            foreach (Aspose.Html.Dom.Node node in linkNodes)
            {
                var linkElement = node as Aspose.Html.Dom.Element;
                if (linkElement == null) continue;

                string href = linkElement.GetAttribute("href");
                if (string.IsNullOrEmpty(href)) continue;

                string cssFilePath = Path.Combine(dataDir, href);
                if (!File.Exists(cssFilePath)) continue;

                string linkedCss = File.ReadAllText(cssFilePath);

                // Create a <style> element with the CSS content
                Aspose.Html.HTMLStyleElement styleElement = document.CreateElement("style") as Aspose.Html.HTMLStyleElement;
                styleElement.TextContent = linkedCss;

                // Ensure <head> exists
                Aspose.Html.HTMLHeadElement head = document.QuerySelector("head") as Aspose.Html.HTMLHeadElement;
                if (head == null)
                {
                    head = document.CreateElement("head") as Aspose.Html.HTMLHeadElement;
                    document.DocumentElement.AppendChild(head);
                }

                head.AppendChild(styleElement);
                // Remove the original <link> element
                linkElement.ParentNode.RemoveChild(linkElement);
            }

            // Set DOCX save options (embed fonts)
            Aspose.Html.Saving.DocSaveOptions saveOptions = new Aspose.Html.Saving.DocSaveOptions();
            saveOptions.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;

            // Convert HTML to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(document, saveOptions, outputPath);

            Console.WriteLine("Conversion completed. DOCX saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}