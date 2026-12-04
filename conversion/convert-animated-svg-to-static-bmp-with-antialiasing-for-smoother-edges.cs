// Convert an animated SVG to a static BMP while enabling antialiasing for smoother edges.

using System;

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Input SVG file path
                string documentPath = "sample.svg";
                // Output BMP file path
                string savePath = "output.bmp";

                // Create a minimal animated SVG if it does not exist
                if (!System.IO.File.Exists(documentPath))
                {
                    string svgContent = @"<svg width='200' height='200' xmlns='http://www.w3.org/2000/svg'>
  <rect width='200' height='200' fill='red' />
  <circle cx='100' cy='100' r='80' fill='green'>
    <animate attributeName='r' from='80' to='20' dur='2s' repeatCount='indefinite' />
  </circle>
</svg>";
                    System.IO.File.WriteAllText(documentPath, svgContent);
                }

                // Load the SVG document
                Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);

                // Set up image save options for BMP with antialiasing
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
                options.UseAntialiasing = true;
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;
                options.BackgroundColor = System.Drawing.Color.White;

                // Convert the SVG to a static BMP image
                Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);

                Console.WriteLine("Conversion completed successfully. Output saved to: " + savePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}