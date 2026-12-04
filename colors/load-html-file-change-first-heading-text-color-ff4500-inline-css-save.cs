// Load an HTML file, change the first heading's text color to #FF4500 using inline CSS, and save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output file paths
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "modified.html");

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Original Heading</h1><p>Sample paragraph.</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get all <h1> elements
            HTMLCollection headings = document.GetElementsByTagName("h1");

            // Change the color of the first heading if it exists
            if (headings.Length > 0)
            {
                HTMLElement firstHeading = (HTMLElement)headings[0];
                firstHeading.Style.Color = "#FF4500";
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("Modified HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}