// Load an HTML file, change the first anchor's text color to #FF8C00 via inline CSS, and save.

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
            // Define input and output file paths
            string inputPath = "sample.html";
            string outputPath = "modified.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><a href=\"https://example.com\">Link</a></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all anchor elements
            Aspose.Html.Collections.HTMLCollection anchors = document.GetElementsByTagName("a");

            // Change the first anchor's text color via inline CSS
            if (anchors.Length > 0)
            {
                Aspose.Html.HTMLElement firstAnchor = (Aspose.Html.HTMLElement)anchors[0];
                firstAnchor.Style.Color = "#FF8C00";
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