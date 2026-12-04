// Load HTML, generate heading IDs, set ImageRenderingOptions VerticalResolution to 150, render to JPEG, save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string outputPath = "output.jpg";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<h1>Title</h1>
<h2>Section</h2>
<h3>Subsection</h3>
<p>Some content here.</p>
</body>
</html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Generate IDs for all heading elements (h1-h6)
            var headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");
            int idCounter = 1;
            foreach (var node in headings)
            {
                var heading = node as Aspose.Html.HTMLElement;
                if (heading != null)
                {
                    // Assign an ID if not already present
                    if (string.IsNullOrEmpty(heading.Id))
                    {
                        heading.Id = "heading-" + idCounter;
                        idCounter++;
                    }
                }
            }

            // Configure image save options for JPEG with vertical resolution 150 DPI
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.VerticalResolution = 150;
            options.HorizontalResolution = 150;

            // Convert HTML to JPEG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}