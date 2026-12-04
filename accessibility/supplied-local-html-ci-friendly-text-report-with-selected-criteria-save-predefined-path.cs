// For supplied local HTML, create a CI-friendly text report with selected criteria and save to a predefined path.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string reportPath = "report.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head>
    <title>Sample Document</title>
</head>
<body>
    <h1>Welcome</h1>
    <p>First paragraph.</p>
    <p>Second paragraph.</p>
    <img src='image1.png' alt='Image 1' />
    <a href='https://example.com'>Example Link</a>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the local file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Extract required information
            string title = document.Title ?? string.Empty;
            Aspose.Html.Collections.HTMLCollection paragraphs = document.GetElementsByTagName("p");
            int paragraphCount = paragraphs.Length;
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");
            int imageCount = images.Length;
            Aspose.Html.Collections.HTMLCollection links = document.GetElementsByTagName("a");
            int linkCount = links.Length;

            // Build the text report
            StringBuilder reportBuilder = new StringBuilder();
            reportBuilder.AppendLine("HTML Document Report");
            reportBuilder.AppendLine("--------------------");
            reportBuilder.AppendLine($"Title: {title}");
            reportBuilder.AppendLine($"Paragraph count: {paragraphCount}");
            reportBuilder.AppendLine($"Image count: {imageCount}");
            reportBuilder.AppendLine($"Link count: {linkCount}");

            // Save the report to the predefined path
            File.WriteAllText(reportPath, reportBuilder.ToString());

            Console.WriteLine($"Report generated successfully at '{reportPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}