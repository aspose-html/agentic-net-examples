// Create an HTML document from an SVG file, add descriptive text, and export it to MHTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string svgPath = "sample.svg";
            string outputPath = "output.mhtml";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(svgPath))
            {
                string minimalSvg = @"<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg""><circle cx=""100"" cy=""100"" r=""80"" fill=""green"" /></svg>";
                File.WriteAllText(svgPath, minimalSvg);
            }

            // Read SVG content
            string svgContent = File.ReadAllText(svgPath);

            // Build HTML content that includes the SVG and descriptive text
            string htmlContent = $"<html><body><h1>Sample SVG Image</h1>{svgContent}<p>This SVG illustrates a simple green circle.</p></body></html>";

            // Create HTML document from the inline HTML string
            Aspose.Html.Url baseUri = new Aspose.Html.Url("about:blank");
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Set up MHTML save options
            Aspose.Html.Saving.MHTMLSaveOptions options = new Aspose.Html.Saving.MHTMLSaveOptions();

            // Convert HTML document to MHTML
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine($"MHTML file saved to: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}