// Convert HTML to PDF after inserting table of contents and PDF bookmarks, then save as toc_bookmarks.pdf.

class Program
{
    static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><head><title>Sample</title></head><body>" +
                          "<h1>Table of Contents</h1>" +
                          "<ul>" +
                          "<li><a href=\"#section1\">Section 1</a></li>" +
                          "<li><a href=\"#section2\">Section 2</a></li>" +
                          "</ul>" +
                          "<h2 id=\"section1\">Section 1</h2><p>Content of section 1.</p>" +
                          "<h2 id=\"section2\">Section 2</h2><p>Content of section 2.</p>" +
                          "</body></html>";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank");
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            string outputPath = "toc_bookmarks.pdf";

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            System.Console.WriteLine("PDF saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}