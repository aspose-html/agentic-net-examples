// Load HTML, set PdfRenderingOptions.BackgroundColor to Lavender, enable PageSetup.AdjustToWidestPage, render to PDF, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><h1>Hello, PDF!</h1></body></html>";

            // Load HTML from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure PDF save options
            var options = new Aspose.Html.Saving.PdfSaveOptions();
            options.BackgroundColor = System.Drawing.Color.Lavender;
            options.PageSetup.AdjustToWidestPage = true;

            // Output PDF file path
            string pdfPath = "output.pdf";

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}