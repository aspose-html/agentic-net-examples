// Configure PdfSaveOptions to set a custom PDF version number for compatibility with older readers.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Sample HTML content
                string htmlContent = "<!DOCTYPE html><html><body><h1>Hello, PDF!</h1></body></html>";
                // Base URI for the HTML content
                Aspose.Html.Url baseUri = new Aspose.Html.Url("about:blank");
                // Load the HTML document from the inline content
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);
                // Configure PDF save options
                Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
                pdfOptions.HorizontalResolution = 300;
                pdfOptions.VerticalResolution = 300;
                pdfOptions.BackgroundColor = System.Drawing.Color.White;
                // Note: PdfSaveOptions does not provide a property to set the PDF version; this feature is not supported.
                // Define the output PDF file path
                string outputPath = "output.pdf";
                // Convert HTML to PDF
                Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPath);
                System.Console.WriteLine("PDF saved to " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine(ex.Message);
            }
        }
    }
}