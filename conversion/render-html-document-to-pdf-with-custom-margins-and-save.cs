// Render an HTML document to PDF using HtmlRenderer, set custom margins via PdfRenderingOptions, and save the PDF.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file and output PDF file paths
            string htmlPath = "sample.html";
            string pdfPath = "output.pdf";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(htmlPath, htmlContent);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Configure PDF rendering options with custom margins
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();

            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Length.FromInches(1.0),
                Aspose.Html.Drawing.Length.FromInches(1.0),
                Aspose.Html.Drawing.Length.FromInches(1.0),
                Aspose.Html.Drawing.Length.FromInches(1.0));

            // Define page size (A4: 595x842 points) and assign margin
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(595, 842);
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, margin);
            options.PageSetup.AnyPage = page;

            // Create renderer and PDF device
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, pdfPath);

            // Render HTML to PDF
            renderer.Render(device, document);

            System.Console.WriteLine("PDF successfully created at: " + pdfPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}