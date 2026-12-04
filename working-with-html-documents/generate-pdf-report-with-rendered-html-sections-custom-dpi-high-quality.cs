// Generate a PDF report that includes rendered HTML sections with custom DPI for high quality.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML sections
            string html1 = "<html><body><h1>Section 1</h1><p>This is the first section.</p></body></html>";
            string html2 = "<html><body><h2>Section 2</h2><p>Second section content.</p></body></html>";

            // Load HTML content into documents (inline HTML requires base URI)
            Aspose.Html.HTMLDocument doc1 = new Aspose.Html.HTMLDocument(html1, "about:blank");
            Aspose.Html.HTMLDocument doc2 = new Aspose.Html.HTMLDocument(html2, "about:blank");

            // Configure PDF save options with custom DPI and background color
            Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            pdfOptions.HorizontalResolution = 300;
            pdfOptions.VerticalResolution = 300;
            pdfOptions.BackgroundColor = System.Drawing.Color.AliceBlue;

            // Define page size (A4) and zero margins
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(595, 842);
            Aspose.Html.Drawing.Margin pageMargin = new Aspose.Html.Drawing.Margin(0, 0, 0, 0);
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, pageMargin);
            pdfOptions.PageSetup.AnyPage = page;

            // Create renderer and PDF device
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, "Report.pdf");

            // Render multiple HTML documents into a single PDF
            renderer.Render(device, doc1, doc2);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}