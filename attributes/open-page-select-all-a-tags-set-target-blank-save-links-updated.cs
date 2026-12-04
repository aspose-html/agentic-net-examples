// Open page.html, select all 'a' tags, set target attribute to '_blank', and save links_updated.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "links_updated.html";

            // Create a minimal sample file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<p>Sample paragraph with <a href=""https://example.com"">link</a>.</p>
<a href=""https://dotnet.microsoft.com"">Another link</a>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            using (var document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Get all <a> elements
                Aspose.Html.Collections.HTMLCollection links = document.GetElementsByTagName("a");

                // Set target="_blank" for each link
                for (int i = 0; i < links.Length; i++)
                {
                    var element = links[i] as Aspose.Html.Dom.Element;
                    if (element != null)
                    {
                        element.SetAttribute("target", "_blank");
                    }
                }

                // Save the modified document
                document.Save(outputPath);
            }

            Console.WriteLine($"Links updated and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}