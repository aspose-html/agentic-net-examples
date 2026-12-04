// Load a local HTML document, clone an existing paragraph node with CloneNode(true), append the clone, and record the total paragraph count in a report.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string inputPath = "sample.html";
            string outputPath = "modified.html";
            string reportPath = "report.txt";

            // Ensure a sample HTML file exists
            if (!File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Original paragraph.</p></body></html>";
                File.WriteAllText(inputPath, sampleContent);
            }

            // Load the local HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get all paragraph elements
            HTMLCollection paragraphs = document.GetElementsByTagName("p");

            // Clone the first paragraph if it exists and append the clone to the body
            if (paragraphs.Length > 0)
            {
                Node originalParagraph = paragraphs[0];
                Node clonedParagraph = originalParagraph.CloneNode(true);
                document.Body.AppendChild(clonedParagraph);
            }

            // Re-fetch paragraphs to get the updated count
            paragraphs = document.GetElementsByTagName("p");
            int totalParagraphs = paragraphs.Length;

            // Save the modified document
            document.Save(outputPath);

            // Write the report with the total paragraph count
            File.WriteAllText(reportPath, $"Total paragraphs: {totalParagraphs}");

            // Inform the user
            Console.WriteLine("Processing completed successfully.");
            Console.WriteLine($"Modified HTML saved to: {outputPath}");
            Console.WriteLine($"Report saved to: {reportPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}