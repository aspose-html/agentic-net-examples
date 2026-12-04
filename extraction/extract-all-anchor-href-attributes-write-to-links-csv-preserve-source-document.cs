// Extract all anchor href attributes, write them to links.csv, and preserve the source document.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string copyPath = "sample_copy.html";
            string csvPath = "links.csv";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <a href=""https://example.com/page1"">Page 1</a>
    <a href=""https://example.com/page2"">Page 2</a>
    <a href=""mailto:test@example.com"">Email</a>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document (preserve original file)
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Copy the source document to preserve it
                document.Save(copyPath);

                // Get all anchor elements
                Aspose.Html.Collections.HTMLCollection anchors = document.GetElementsByTagName("a");

                // Prepare list of link data
                List<string> csvLines = new List<string>();
                csvLines.Add("Href,Text"); // header

                for (int i = 0; i < anchors.Length; i++)
                {
                    Aspose.Html.Dom.Element link = anchors[i] as Aspose.Html.Dom.Element;
                    if (link != null)
                    {
                        string href = link.GetAttribute("href");
                        string text = link.TextContent != null ? link.TextContent.Trim() : string.Empty;

                        if (!string.IsNullOrEmpty(href))
                        {
                            // Escape double quotes in values
                            string escapedHref = href.Replace("\"", "\"\"");
                            string escapedText = text.Replace("\"", "\"\"");
                            csvLines.Add($"\"{escapedHref}\",\"{escapedText}\"");
                        }
                    }
                }

                // Write CSV file
                File.WriteAllLines(csvPath, csvLines);
            }

            Console.WriteLine("Link extraction completed. CSV saved to " + Path.GetFullPath(csvPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}