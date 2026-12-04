// Merge several HTML files into one PDF and set a rendering timeout of 30 seconds using HtmlRenderer.Render overload.

using System;
using System.IO;
using System.Drawing;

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
            string outputPath = "merged.pdf";

            if (!File.Exists(inputPath1))
                File.WriteAllText(inputPath1, "<html><body><h1>Document 1</h1><p>First page content.</p></body></html>");
            if (!File.Exists(inputPath2))
                File.WriteAllText(inputPath2, "<html><body><h1>Document 2</h1><p>Second page content.</p></body></html>");
            if (!File.Exists(inputPath3))
                File.WriteAllText(inputPath3, "<html><body><h1>Document 3</h1><p>Third page content.</p></body></html>");

            // Load HTML documents
            Aspose.Html.HTMLDocument document1 = new Aspose.Html.HTMLDocument(inputPath1);
            Aspose.Html.HTMLDocument document2 = new Aspose.Html.HTMLDocument(inputPath2);
            Aspose.Html.HTMLDocument document3 = new Aspose.Html.HTMLDocument(inputPath3);

            // Configure PDF rendering options
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842)); // A4 size in points
            options.BackgroundColor = Color.White;

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            // Create renderer
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();

            // Render with a 30‑second timeout
            renderer.Render(device, TimeSpan.FromSeconds(30), document1, document2, document3);

            Console.WriteLine("PDF successfully created at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}