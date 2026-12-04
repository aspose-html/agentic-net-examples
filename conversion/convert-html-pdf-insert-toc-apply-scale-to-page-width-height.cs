// Convert HTML to PDF after inserting TOC and applying ScaleToPageWidth and ScaleToPageHeight flags, save as toc_scaled.pdf.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body>" +
                          "<div id='toc'><h2>Table of Contents</h2><ul>" +
                          "<li><a href='#section1'>Section 1</a></li>" +
                          "<li><a href='#section2'>Section 2</a></li>" +
                          "</ul></div>" +
                          "<h1>Title</h1>" +
                          "<h2 id='section1'>Section 1</h2><p>Content of section 1.</p>" +
                          "<h2 id='section2'>Section 2</h2><p>Content of section 2.</p>" +
                          "</body></html>";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank");

            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.FitToContentWidth |
                                                  Aspose.Html.Rendering.PageLayoutOptions.FitToContentHeight;

            string savePath = "toc_scaled.pdf";

            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, savePath);
            document.RenderTo(device);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}