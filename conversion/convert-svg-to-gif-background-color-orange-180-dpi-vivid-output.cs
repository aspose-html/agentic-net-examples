// Convert SVG to GIF with background color set to System.Drawing.Color.Orange and resolution 180 DPI for vivid output.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output GIF paths
            string inputPath = "sample.svg";
            string outputPath = "output.gif";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <rect width='200' height='200' fill='lightblue'/>
  <circle cx='100' cy='100' r='80' fill='green'/>
</svg>";
                System.IO.File.WriteAllText(inputPath, svgContent);
            }

            // Load the SVG document
            using (Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(inputPath))
            {
                // Configure image save options for GIF
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
                options.HorizontalResolution = 180;
                options.VerticalResolution = 180;
                options.BackgroundColor = System.Drawing.Color.Orange;
                options.UseAntialiasing = true;

                // Convert SVG to GIF
                Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
            }

            System.Console.WriteLine($"SVG has been successfully converted to GIF: {outputPath}");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("An error occurred during conversion:");
            System.Console.WriteLine(ex.Message);
        }
    }
}