// Using supplied local HTML, create a style element with -aspose- functions for total page count in footer, render PDF.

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

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document from the file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Prepare CSS that uses -aspose- functions for page numbering
            string styleContent = "@page { @bottom-center { content: \"Page \" counter(-aspose-page-number) \" of \" counter(-aspose-total-pages); } }";

            // Locate the <head> element
            Aspose.Html.Collections.HTMLCollection headCollection = document.GetElementsByTagName("head");
            if (headCollection.Length > 0)
            {
                Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)headCollection[0];

                // Create a <style> element and set its CSS
                Aspose.Html.HTMLElement styleElement = (Aspose.Html.HTMLElement)document.CreateElement("style");
                styleElement.InnerHTML = styleContent;

                // Append the style to the head
                head.AppendChild(styleElement);
            }

            // Set up PDF rendering options (default options are sufficient)
            var pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();

            // Create a PDF device with the output path
            var pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPath);

            // Render the HTML document to PDF
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(pdfDevice, document);

            Console.WriteLine($"PDF successfully generated at: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}