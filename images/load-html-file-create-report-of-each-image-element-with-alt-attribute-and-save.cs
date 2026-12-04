// Load an HTML file, create a report of each image element with its alt attribute, and save it.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string reportPath = "image_report.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <img src='image1.png' alt='First image' />
    <img src='image2.jpg' />
    <img src='image3.gif' alt='   ' />
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // Build the report
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Image Report");
            sb.AppendLine("============");
            foreach (Aspose.Html.Dom.Element node in images)
            {
                Aspose.Html.HTMLImageElement img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    string src = img.GetAttribute("src");
                    string alt = img.GetAttribute("alt");
                    if (string.IsNullOrWhiteSpace(alt))
                    {
                        alt = "(no alt text)";
                    }
                    sb.AppendLine($"Source: {src}");
                    sb.AppendLine($"Alt: {alt}");
                    sb.AppendLine();
                }
            }

            // Save the report to a file
            File.WriteAllText(reportPath, sb.ToString());

            Console.WriteLine($"Report generated: {reportPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}