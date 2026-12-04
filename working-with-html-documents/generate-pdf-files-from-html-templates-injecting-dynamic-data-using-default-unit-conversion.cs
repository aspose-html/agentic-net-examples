// Generate PDF files from HTML templates, injecting dynamic data and using default unit conversion.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // HTML template with a placeholder
            string template = "<html><body><h1>Hello, {{name}}!</h1></body></html>";
            // Inject dynamic data
            string html = template.Replace("{{name}}", "World");

            // Load HTML content (inline) with a base URI
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Configure PDF rendering options
            var options = new Aspose.Html.Saving.PdfSaveOptions();
            // Set page size (default unit conversion, using pixel dimensions)
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842));
            // Set background color
            options.BackgroundColor = System.Drawing.Color.White;

            // Output PDF file path
            string outputPath = "output.pdf";

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("PDF generated at: " + System.IO.Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}