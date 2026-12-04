// Render an HTML file to PDF with PdfDevice flattening form fields via PdfRenderingOptions.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file and output PDF file paths
            string sourcePath = "sample.html";
            string outputPath = "output.pdf";

            // Create a minimal HTML file with a form field if it does not exist
            if (!File.Exists(sourcePath))
            {
                string htmlContent = "<!DOCTYPE html><html><body>" +
                                     "<form><input type='text' name='sample' value='Test Value'></form>" +
                                     "</body></html>";
                File.WriteAllText(sourcePath, htmlContent);
            }

            // Load the HTML document from the file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);

            // Configure PDF rendering options to flatten form fields
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions renderOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            renderOptions.FormFieldBehaviour = Aspose.Html.Rendering.Pdf.FormFieldBehaviour.Flattened;

            // Create a PDF device with the rendering options and output path
            Aspose.Html.Rendering.Pdf.PdfDevice pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(renderOptions, outputPath);

            // Render the HTML document to PDF
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(pdfDevice, document);

            Console.WriteLine("HTML has been successfully rendered to PDF with flattened form fields.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}