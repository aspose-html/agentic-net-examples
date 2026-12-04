// Load an HTML file, change the first span's text color to #DC143C via inline CSS, and save.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><span>Original Text</span></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Find the first <span> element and change its text color
            Aspose.Html.Collections.HTMLCollection spans = document.GetElementsByTagName("span");
            if (spans.Length > 0)
            {
                Aspose.Html.HTMLElement firstSpan = (Aspose.Html.HTMLElement)spans[0];
                firstSpan.Style.Color = "#DC143C";
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}