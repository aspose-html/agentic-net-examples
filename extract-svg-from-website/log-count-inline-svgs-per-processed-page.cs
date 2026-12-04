// Log the count of inline SVGs found on each processed page.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output folders
            string inputFolder = "InputHtml";
            string outputFolder = "Output";

            // Ensure folders exist
            if (!Directory.Exists(inputFolder))
                Directory.CreateDirectory(inputFolder);
            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            // Create a sample HTML file with inline SVGs
            string sampleHtmlPath = Path.Combine(inputFolder, "sample.html");
            string sampleHtmlContent = @"
<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <h1>Test Page</h1>
    <svg width='100' height='100'><circle cx='50' cy='50' r='40' stroke='green' fill='yellow' /></svg>
    <p>Some text here.</p>
    <svg width='50' height='50'><rect width='50' height='50' style='fill:blue;'/></svg>
</body>
</html>";
            File.WriteAllText(sampleHtmlPath, sampleHtmlContent);

            // Get all HTML files in the input folder
            string[] htmlFiles = Directory.GetFiles(inputFolder, "*.html");

            foreach (string htmlPath in htmlFiles)
            {
                // Load the HTML document
                HTMLDocument document = new HTMLDocument(htmlPath);

                // Get all inline SVG elements
                HTMLCollection svgs = document.GetElementsByTagName("svg");

                // Log the count
                Console.WriteLine($"File: {Path.GetFileName(htmlPath)} - Inline SVG count: {svgs.Length}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}