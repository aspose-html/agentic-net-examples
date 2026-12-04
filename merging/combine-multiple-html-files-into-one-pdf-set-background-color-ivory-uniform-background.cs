// Combine multiple HTML files into one PDF and set PdfRenderingOptions.BackgroundColor to ivory for a uniform background.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML files
            string baseDir = System.IO.Path.Combine(System.Environment.CurrentDirectory, "HTMLSamples");
            System.IO.Directory.CreateDirectory(baseDir);

            string html1Path = System.IO.Path.Combine(baseDir, "page1.html");
            string html2Path = System.IO.Path.Combine(baseDir, "page2.html");
            string html3Path = System.IO.Path.Combine(baseDir, "page3.html");

            System.IO.File.WriteAllText(html1Path, "<html><body><h1>Page 1</h1><p>Content of first page.</p></body></html>");
            System.IO.File.WriteAllText(html2Path, "<html><body><h1>Page 2</h1><p>Content of second page.</p></body></html>");
            System.IO.File.WriteAllText(html3Path, "<html><body><h1>Page 3</h1><p>Content of third page.</p></body></html>");

            // Load HTML documents
            Aspose.Html.HTMLDocument doc1 = new Aspose.Html.HTMLDocument(html1Path);
            Aspose.Html.HTMLDocument doc2 = new Aspose.Html.HTMLDocument(html2Path);
            Aspose.Html.HTMLDocument doc3 = new Aspose.Html.HTMLDocument(html3Path);

            // Configure PDF rendering options with ivory background
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.BackgroundColor = System.Drawing.Color.Ivory;

            // Output PDF path
            string outputPdf = System.IO.Path.Combine(baseDir, "combined.pdf");

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPdf);

            // Render all documents into a single PDF
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(device, doc1, doc2, doc3);

            Console.WriteLine("PDF created at: " + outputPdf);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}