// Set PdfRenderingOptions.PageSize to custom dimensions of 7 by 10 inches for niche document formats.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><h1>Custom PDF Size Example</h1></body></html>";
            // Base URI for the HTML document
            Aspose.Html.Url baseUri = new Aspose.Html.Url("about:blank");
            // Load HTML document from string content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Create PDF rendering options with custom page size (7 x 10 inches)
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();

            // Define page size using Length.FromInches
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Length.FromInches(7f),
                Aspose.Html.Drawing.Length.FromInches(10f));

            // Define zero margin (optional)
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Length.FromInches(0f));

            // Create a page with the custom size and margin
            Aspose.Html.Drawing.Page customPage = new Aspose.Html.Drawing.Page(pageSize, margin);

            // Apply the custom page to the rendering options
            pdfOptions.PageSetup.AnyPage = customPage;

            // Output PDF file path
            string outputPath = "custom_page.pdf";

            // Create PDF device with the options and output path
            Aspose.Html.Rendering.Pdf.PdfDevice pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPath);

            // Render the HTML document to PDF
            Aspose.Html.Rendering.HtmlRenderer renderer = new Aspose.Html.Rendering.HtmlRenderer();
            renderer.Render(pdfDevice, document);

            Console.WriteLine("PDF generated successfully at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}