// Set CssOptions.MediaType to Print for XPS conversion to reflect printed media styling.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content with print media CSS
            string htmlContent = "<html><head><style>@media print { body { color: red; } }</style></head><body>Hello World</body></html>";

            // Load HTML document from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure XPS save options and set CSS media type to Print
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

            // Output XPS file path
            string outputPath = "output.xps";

            // Convert HTML to XPS
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion to XPS completed successfully. Output file: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}