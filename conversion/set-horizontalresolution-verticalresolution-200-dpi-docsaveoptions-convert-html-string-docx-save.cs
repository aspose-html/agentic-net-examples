// Set both HorizontalResolution and VerticalResolution to 200 DPI in DocSaveOptions, convert an HTML string to DOCX, and save.

using System;

namespace AsposeHtmlDocxExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Define HTML content
                string htmlContent = "<html><body><h1>Hello World</h1><p>This is a sample HTML converted to DOCX.</p></body></html>";
                // Base URI for the HTML content
                string baseUri = "about:blank";

                // Load HTML from string
                var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

                // Configure DOCX save options with DPI settings
                var options = new Aspose.Html.Saving.DocSaveOptions();
                options.HorizontalResolution = 200;
                options.VerticalResolution = 200;
                options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

                // Output file path
                string outputPath = "output.docx";

                // Convert HTML to DOCX
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

                Console.WriteLine("Conversion completed successfully. Output file: " + outputPath);
            }
            catch (System.Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}