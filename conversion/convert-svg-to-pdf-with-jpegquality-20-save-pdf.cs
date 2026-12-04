// Convert an SVG file to PDF with JpegQuality set to 20 and save the PDF.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input SVG and output PDF paths
            string svgPath = "sample.svg";
            string pdfPath = "output.pdf";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(svgPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                System.IO.File.WriteAllText(svgPath, svgContent);
            }

            // Configure PDF save options with JPEG quality
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.JpegQuality = 20;

            // Convert SVG to PDF
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, pdfPath);

            Console.WriteLine("SVG has been successfully converted to PDF with JPEG quality set to 20.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}