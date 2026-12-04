// Render an SVG with complex shapes to GIF using antialiasing enabled for smoother curves.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample SVG content with complex shapes
            string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <defs>
    <radialGradient id=""grad1"" cx=""50%"" cy=""50%"" r=""50%"" fx=""50%"" fy=""50%"">
      <stop offset=""0%"" style=""stop-color:rgb(255,255,0);stop-opacity:1"" />
      <stop offset=""100%"" style=""stop-color:rgb(255,0,0);stop-opacity:1"" />
    </radialGradient>
  </defs>
  <rect x=""10"" y=""10"" width=""180"" height=""180"" fill=""url(#grad1)"" stroke=""black"" stroke-width=""2"" />
  <circle cx=""100"" cy=""100"" r=""60"" fill=""none"" stroke=""blue"" stroke-width=""4"" />
  <path d=""M20,180 C40,10 160,10 180,180"" fill=""none"" stroke=""green"" stroke-width=""3"" />
  <text x=""100"" y=""105"" font-family=""Arial"" font-size=""20"" fill=""white"" text-anchor=""middle"">SVG</text>
</svg>";

            // Create SVG document from the string content
            var svgDocument = new Aspose.Html.Dom.Svg.SVGDocument(svgContent, "about:blank");

            // Configure image save options for GIF with antialiasing
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            options.UseAntialiasing = true;

            // Output file path
            string outputPath = "output.gif";

            // Convert SVG to GIF
            Aspose.Html.Converters.Converter.ConvertSVG(svgDocument, options, outputPath);

            Console.WriteLine($"SVG has been successfully rendered to GIF at '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}