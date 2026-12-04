// Add target="_blank" to external class links using QuerySelectorAll and save updated HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<p>Visit <a class=""external"" href=""https://example.com"">Example</a> site.</p>
<p>Internal <a href=""page.html"">Page</a> link.</p>
</body>
</html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Select all links with class "external"
            Aspose.Html.Collections.NodeList nodes = document.QuerySelectorAll("a.external");

            // Add target="_blank" to each selected link
            for (int i = 0; i < nodes.Length; i++)
            {
                Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)nodes[i];
                element.SetAttribute("target", "_blank");
            }

            // Save the updated HTML
            document.Save(outputPath);

            Console.WriteLine($"Updated HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}