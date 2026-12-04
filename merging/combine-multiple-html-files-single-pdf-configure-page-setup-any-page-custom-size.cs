// Combine multiple HTML files into a single PDF and configure PdfRenderingOptions.PageSetup.AnyPage to use a custom size.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML files
            string inputPath1 = "input1.html";
            string inputPath2 = "input2.html";
            string inputPath3 = "input3.html";

            if (!File.Exists(inputPath1))
            {
                File.WriteAllText(inputPath1, "<!DOCTYPE html><html><body><h1>Document 1</h1><p>First HTML content.</p></body></html>");
            }
            if (!File.Exists(inputPath2))
            {
                File.WriteAllText(inputPath2, "<!DOCTYPE html><html><body><h1>Document 2</h1><p>Second HTML content.</p></body></html>");
            }
            if (!File.Exists(inputPath3))
            {
                File.WriteAllText(inputPath3, "<!DOCTYPE html><html><body><h1>Document 3</h1><p>Third HTML content.</p></body></html>");
            }

            // Load HTML documents
            Aspose.Html.HTMLDocument document1 = new Aspose.Html.HTMLDocument(inputPath1, "about:blank");
            Aspose.Html.HTMLDocument document2 = new Aspose.Html.HTMLDocument(inputPath2, "about:blank");
            Aspose.Html.HTMLDocument document3 = new Aspose.Html.HTMLDocument(inputPath3, "about:blank");

            // Configure PDF rendering options with custom page size (e.g., 595x842 points ~ A4)
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842));
            options.BackgroundColor = System.Drawing.Color.White;

            // Output PDF path
            string savePath = "combined.pdf";

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, savePath);

            // Render multiple documents into a single PDF
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, document1, document2, document3);

            // Dispose resources
            renderer.Dispose();
            device.Dispose();
            document1.Dispose();
            document2.Dispose();
            document3.Dispose();

            Console.WriteLine("PDF created successfully at: " + Path.GetFullPath(savePath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}