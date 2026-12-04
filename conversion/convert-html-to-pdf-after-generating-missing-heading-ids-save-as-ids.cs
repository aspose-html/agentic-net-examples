// Convert HTML to PDF after generating missing heading IDs and save as ids.pdf.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "ids.pdf";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<h1>First Heading</h1>
<h2>Second Heading</h2>
<h3 id=""existing-id"">Third Heading with ID</h3>
<h4>Fourth Heading</h4>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Find all heading elements (h1-h6)
            Aspose.Html.Collections.NodeList headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

            for (int i = 0; i < headings.Length; i++)
            {
                Aspose.Html.Dom.Node node = headings[i];
                Aspose.Html.HTMLElement heading = node as Aspose.Html.HTMLElement;
                if (heading != null && !heading.HasAttribute("id"))
                {
                    // Generate a simple ID based on index
                    string generatedId = "heading_" + i;
                    heading.SetAttribute("id", generatedId);
                }
            }

            // Convert the modified HTML to PDF
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. PDF saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}