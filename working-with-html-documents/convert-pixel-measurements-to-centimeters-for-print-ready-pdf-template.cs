// Convert pixel measurements to centimeters for use in a print‑ready PDF template.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Predefined pixel values
            double widthPixels = 800;
            double heightPixels = 600;

            const double ppi = 96.0;

            // Convert to inches
            double widthInches = widthPixels / ppi;
            double heightInches = heightPixels / ppi;

            // Convert to centimeters
            double widthCentimeters = widthInches * 2.54;
            double heightCentimeters = heightInches * 2.54;

            // Convert to millimeters
            double widthMillimeters = widthCentimeters * 10.0;
            double heightMillimeters = heightCentimeters * 10.0;

            // Convert to points
            double widthPoints = widthInches * 72.0;
            double heightPoints = heightInches * 72.0;

            // Convert to picas
            double widthPicas = widthInches * 6.0;
            double heightPicas = heightInches * 6.0;

            // Output results
            Console.WriteLine($"Width: {widthPixels} px = {widthCentimeters:F2} cm");
            Console.WriteLine($"Height: {heightPixels} px = {heightCentimeters:F2} cm");
            Console.WriteLine($"Width: {widthMillimeters:F2} mm, Height: {heightMillimeters:F2} mm");
            Console.WriteLine($"Width: {widthPoints:F2} pt, Height: {heightPoints:F2} pt");
            Console.WriteLine($"Width: {widthPicas:F2} pc, Height: {heightPicas:F2} pc");

            // Prepare a simple HTML file for PDF conversion
            string htmlContent = "<html><body><h1>Print‑Ready PDF</h1><p>Generated from pixel dimensions.</p></body></html>";
            string inputHtmlPath = "sample.html";
            string outputPdfPath = "output.pdf";
            File.WriteAllText(inputHtmlPath, htmlContent);

            // Configure PDF rendering options with page size based on centimeters
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.PageSetup.AnyPage = new Page(
                new Size(
                    Length.FromCentimeters(widthCentimeters),
                    Length.FromCentimeters(heightCentimeters)));

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(inputHtmlPath, pdfOptions, outputPdfPath);

            Console.WriteLine($"PDF generated at: {Path.GetFullPath(outputPdfPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}