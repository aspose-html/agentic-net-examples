// Write a wrapper function that abstracts Converter.ConvertSVG calls for different target formats.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create a minimal SVG file
            string svgPath = "sample.svg";
            string svgContent = @"<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg""><rect width=""200"" height=""200"" fill=""lightblue""/><circle cx=""100"" cy=""100"" r=""80"" fill=""orange""/></svg>";
            File.WriteAllText(svgPath, svgContent);

            // Convert to JPEG
            ConvertSvg(svgPath, "output.jpg", "jpeg");

            // Convert to PDF
            ConvertSvg(svgPath, "output.pdf", "pdf");

            // Convert to DOCX
            ConvertSvg(svgPath, "output.docx", "docx");

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void ConvertSvg(string svgPath, string outputPath, string format)
    {
        if (string.Equals(format, "jpeg", StringComparison.OrdinalIgnoreCase))
        {
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);
        }
        else if (string.Equals(format, "tiff", StringComparison.OrdinalIgnoreCase))
        {
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);
        }
        else if (string.Equals(format, "pdf", StringComparison.OrdinalIgnoreCase))
        {
            var options = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);
        }
        else if (string.Equals(format, "docx", StringComparison.OrdinalIgnoreCase) || string.Equals(format, "doc", StringComparison.OrdinalIgnoreCase))
        {
            var options = new Aspose.Html.Saving.DocSaveOptions();
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);
        }
        else
        {
            throw new ArgumentException($"Unsupported format: {format}");
        }
    }
}