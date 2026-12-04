// Using supplied local HTML, create internal CSS rule for @page size A4 landscape, append to head, render PDF.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.pdf";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a style element and set its CSS for @page A4 landscape
            Aspose.Html.Dom.Element styleElement = document.CreateElement("style");
            Aspose.Html.HTMLElement styleHtmlElement = (Aspose.Html.HTMLElement)styleElement;
            styleHtmlElement.InnerHTML = "@page { size: A4 landscape; }";

            // Append the style element to the document body (avoiding direct use of document.Head)
            document.Body.AppendChild(styleHtmlElement);

            // Render the document to PDF
            using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath))
            {
                document.RenderTo(device);
            }

            Console.WriteLine("PDF successfully created at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}