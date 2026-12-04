// Embed fonts in PdfSaveOptions during SVG to PDF conversion for consistent text appearance.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample SVG content
            string svgCode = "<svg width=\"200\" height=\"200\" xmlns=\"http://www.w3.org/2000/svg\"><text x=\"10\" y=\"50\" font-family=\"Arial\" font-size=\"24\">Hello, PDF!</text></svg>";

            // Base URI required by the ConvertSVG overload (no external resources used)
            string baseUri = "about:blank";

            // PDF save options – note that Aspose.HTML does not provide a font‑embedding setting for PDF.
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Output PDF file path
            string outputPath = "output.pdf";

            // Perform SVG to PDF conversion
            Aspose.Html.Converters.Converter.ConvertSVG(svgCode, baseUri, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to PDF: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion: " + ex.Message);
        }
    }
}