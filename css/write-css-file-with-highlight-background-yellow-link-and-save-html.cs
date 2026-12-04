// Write CSS file containing .highlight { background: yellow; }, link it, and save HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define output directory and file paths
            string outputDir = "output";
            System.IO.Directory.CreateDirectory(outputDir);
            string cssPath = System.IO.Path.Combine(outputDir, "styles.css");
            string htmlPath = System.IO.Path.Combine(outputDir, "output.html");

            // Write CSS file
            System.IO.File.WriteAllText(cssPath, ".highlight { background: yellow; }");

            // Create HTML document with base URI pointing to the output directory
            string htmlContent = "<!DOCTYPE html><html><head></head><body></body></html>";
            string baseUri = "file:///" + System.IO.Path.GetFullPath(outputDir).Replace("\\", "/") + "/";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Add <link> to CSS in <head>
            Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)document.GetElementsByTagName("head")[0];
            Aspose.Html.HTMLElement link = (Aspose.Html.HTMLElement)document.CreateElement("link");
            link.SetAttribute("rel", "stylesheet");
            link.SetAttribute("href", "styles.css");
            head.AppendChild(link);

            // Add a paragraph with the .highlight class
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)document.GetElementsByTagName("body")[0];
            Aspose.Html.HTMLElement paragraph = (Aspose.Html.HTMLElement)document.CreateElement("p");
            paragraph.SetAttribute("class", "highlight");
            paragraph.TextContent = "Highlighted text";
            body.AppendChild(paragraph);

            // Save the HTML document
            document.Save(htmlPath);
            Console.WriteLine("HTML saved to: " + htmlPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}