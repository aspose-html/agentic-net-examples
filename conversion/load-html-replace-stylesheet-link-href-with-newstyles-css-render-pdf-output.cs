// Load HTML, replace stylesheet link href with newstyles.css, and render PDF output.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Pdf;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPdfPath = "output.pdf";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head>
    <link rel=""stylesheet"" href=""oldstyles.css"">
</head>
<body>
    <h1>Hello World</h1>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Replace stylesheet link href with newstyles.css
            Aspose.Html.Collections.HTMLCollection links = document.GetElementsByTagName("link");
            for (int i = 0; i < links.Length; i++)
            {
                Aspose.Html.HTMLElement link = links[i] as Aspose.Html.HTMLElement;
                if (link != null && link.GetAttribute("rel") == "stylesheet")
                {
                    link.SetAttribute("href", "newstyles.css");
                }
            }

            // Render the modified document to PDF
            Aspose.Html.Rendering.Pdf.PdfDevice pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPdfPath);
            new Aspose.Html.Rendering.HtmlRenderer().Render(pdfDevice, document);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}