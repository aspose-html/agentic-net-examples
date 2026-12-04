// Using supplied local HTML, replace external stylesheet link with updated-style.css and render the document to PDF.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;
using Aspose.Html.Rendering.Pdf;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "output.pdf";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head>
    <link rel=""stylesheet"" href=""old-style.css"">
    <title>Sample</title>
</head>
<body>
    <h1>Hello, World!</h1>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Find all <link> elements and replace the stylesheet href
            Aspose.Html.Collections.HTMLCollection links = document.GetElementsByTagName("link");
            for (int i = 0; i < links.Length; i++)
            {
                Aspose.Html.HTMLElement linkElement = links[i] as Aspose.Html.HTMLElement;
                if (linkElement != null && linkElement.GetAttribute("rel") == "stylesheet")
                {
                    linkElement.SetAttribute("href", "updated-style.css");
                }
            }

            // Render the modified document to PDF
            using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath))
            {
                document.RenderTo(device);
            }

            Console.WriteLine("PDF generated successfully at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}