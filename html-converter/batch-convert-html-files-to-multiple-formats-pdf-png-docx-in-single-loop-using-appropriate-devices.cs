// Batch convert HTML files to multiple formats (PDF, PNG, DOCX) in a single loop using appropriate devices.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Pdf;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = Path.Combine(Directory.GetCurrentDirectory(), "InputHtml");
            string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(outputFolder);

            // Create a sample HTML file if none exist
            if (Directory.GetFiles(inputFolder, "*.html").Length == 0)
            {
                string samplePath = Path.Combine(inputFolder, "sample.html");
                File.WriteAllText(samplePath, "<!DOCTYPE html><html><body><h1>Sample</h1><p>This is a sample HTML file.</p></body></html>");
            }

            foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html"))
            {
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
                {
                    // PDF conversion
                    string pdfPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(htmlPath) + ".pdf");
                    Aspose.Html.Rendering.Pdf.PdfRenderingOptions pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
                    pdfOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842)); // A4 size in points
                    pdfOptions.BackgroundColor = System.Drawing.Color.White;
                    Aspose.Html.Rendering.Pdf.PdfDevice pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, pdfPath);
                    Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
                    renderer.Render(pdfDevice, document);

                    // PNG conversion
                    string pngPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(htmlPath) + ".png");
                    Aspose.Html.Rendering.Image.ImageRenderingOptions imgOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
                    Aspose.Html.Rendering.Image.ImageDevice imgDevice = new Aspose.Html.Rendering.Image.ImageDevice(imgOptions, pngPath);
                    renderer.Render(imgDevice, document);

                    // DOCX conversion
                    string docxPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(htmlPath) + ".docx");
                    Aspose.Html.Saving.DocSaveOptions docOptions = new Aspose.Html.Saving.DocSaveOptions();
                    docOptions.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;
                    Aspose.Html.Converters.Converter.ConvertHTML(document, docOptions, docxPath);
                }
            }

            Console.WriteLine("Batch conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}