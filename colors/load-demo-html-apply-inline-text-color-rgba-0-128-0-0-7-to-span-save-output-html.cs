// Load demo.html, apply inline text color rgba(0,128,0,0.7) to <span>, save output.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "demo.html";
            string outputPath = "output.html";

            // Create a minimal demo.html if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Demo</title></head><body><p>Sample <span>text</span> for testing.</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get all <span> elements
            HTMLCollection spans = document.GetElementsByTagName("span");
            for (int i = 0; i < spans.Length; i++)
            {
                Node node = spans[i];
                if (node is HTMLElement element)
                {
                    // Apply inline text color
                    element.Style.Color = "rgba(0,128,0,0.7)";
                }
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}