// Load supplied local HTML, collect img src attributes ending in .svg without following the references, and save them to a local text report.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string reportPath = "svg_report.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <img src=""image1.png"" alt=""PNG Image"" />
    <img src=""vector1.svg"" alt=""SVG Image 1"" />
    <img src=""images/vector2.SVG"" alt=""SVG Image 2"" />
    <img src=""photo.jpg"" alt=""JPG Image"" />
</body>
</html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document from the file
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Select all <img> elements
            Aspose.Html.Collections.NodeList imgElements = document.QuerySelectorAll("img");

            // Collect src attributes ending with .svg
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < imgElements.Length; i++)
            {
                HTMLElement img = (HTMLElement)imgElements[i];
                string src = img.GetAttribute("src");
                if (!string.IsNullOrEmpty(src) && src.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
                {
                    builder.AppendLine(src);
                }
            }

            // Save the report to a text file
            File.WriteAllText(reportPath, builder.ToString());

            Console.WriteLine($"SVG image sources have been written to '{reportPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}