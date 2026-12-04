// Convert pixel dimensions to inches and use them to calculate physical page dimensions for printing.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Define pixel dimensions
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
            Console.WriteLine($"Width: {widthPixels} px = {widthInches:F2} in = {widthCentimeters:F2} cm = {widthMillimeters:F2} mm = {widthPoints:F2} pt = {widthPicas:F2} pc");
            Console.WriteLine($"Height: {heightPixels} px = {heightInches:F2} in = {heightCentimeters:F2} cm = {heightMillimeters:F2} mm = {heightPoints:F2} pt = {heightPicas:F2} pc");

            // Recalculate millimeters using direct formula (as per rule)
            double widthMillimetersDirect = widthPixels / 96.0 * 25.4;
            double heightMillimetersDirect = heightPixels / 96.0 * 25.4;

            // Prepare image conversion options with physical page size
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Jpeg);
            options.PageSetup.AnyPage = new Page(
                new Size(
                    Length.FromMillimeters(widthMillimetersDirect),
                    Length.FromMillimeters(heightMillimetersDirect)
                )
            );

            // Create a simple HTML file to convert
            string htmlContent = "<!DOCTYPE html><html><body><h1>Sample Page</h1></body></html>";
            string inputPath = Path.Combine(Path.GetTempPath(), "sample.html");
            File.WriteAllText(inputPath, htmlContent);

            // Define output image path
            string outputPath = Path.Combine(Path.GetTempPath(), "sample.jpg");

            // Perform conversion
            Aspose.Html.Converters.Converter.ConvertHTML(inputPath, options, outputPath);

            Console.WriteLine($"Image saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}