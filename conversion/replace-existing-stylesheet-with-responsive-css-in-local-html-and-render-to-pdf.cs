// Using supplied local HTML, replace existing stylesheet link with responsive.css and render the document to PDF.

using System;
using System.IO;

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
    <title>Sample</title>
    <link rel=""stylesheet"" href=""style.css"">
</head>
<body>
    <h1>Hello, World!</h1>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the local file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Replace existing stylesheet link with responsive.css
            Aspose.Html.Collections.HTMLCollection linkElements = document.GetElementsByTagName("link");
            for (int i = 0; i < linkElements.Length; i++)
            {
                Aspose.Html.HTMLElement link = linkElements[i] as Aspose.Html.HTMLElement;
                if (link != null && string.Equals(link.GetAttribute("rel"), "stylesheet", StringComparison.OrdinalIgnoreCase))
                {
                    link.SetAttribute("href", "responsive.css");
                }
            }

            // Render the modified document to PDF
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath);
            document.RenderTo(device);

            Console.WriteLine("PDF successfully created at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}