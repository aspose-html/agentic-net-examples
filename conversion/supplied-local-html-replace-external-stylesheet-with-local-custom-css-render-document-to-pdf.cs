// Using supplied local HTML, replace external stylesheet link with local custom.css and render the document to PDF.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Pdf;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string inputHtmlPath = "input.html";
            string customCssPath = "custom.css";
            string outputPdfPath = "output.pdf";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputHtmlPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head>
    <link rel=""stylesheet"" href=""https://example.com/style.css"">
    <title>Sample</title>
</head>
<body>
    <h1>Hello World</h1>
</body>
</html>";
                File.WriteAllText(inputHtmlPath, sampleHtml);
            }

            // Create a minimal custom CSS file
            if (!File.Exists(customCssPath))
            {
                string sampleCss = "body { background-color: #f0f0f0; }";
                File.WriteAllText(customCssPath, sampleCss);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputHtmlPath);

            // Replace external stylesheet links with the local custom.css
            Aspose.Html.Collections.HTMLCollection links = document.GetElementsByTagName("link");
            for (int i = 0; i < links.Length; i++)
            {
                var linkElement = links[i] as Aspose.Html.HTMLLinkElement;
                if (linkElement != null && string.Equals(linkElement.Rel, "stylesheet", StringComparison.OrdinalIgnoreCase))
                {
                    // Replace href with the local stylesheet
                    linkElement.Href = "custom.css";
                }
            }

            // Render the modified document to PDF
            using (PdfDevice pdfDevice = new PdfDevice(outputPdfPath))
            {
                HtmlRenderer renderer = new HtmlRenderer();
                renderer.Render(pdfDevice, document);
            }

            Console.WriteLine("PDF successfully created at: " + Path.GetFullPath(outputPdfPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}