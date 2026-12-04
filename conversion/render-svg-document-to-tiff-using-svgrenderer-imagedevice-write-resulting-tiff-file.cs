// Render an SVG document to TIFF using SvgRenderer with ImageDevice and write the resulting TIFF file.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Define input SVG and output TIFF paths
                string svgPath = "sample.svg";
                string tiffPath = "output.tiff";

                // Create a minimal SVG file if it does not exist
                if (!System.IO.File.Exists(svgPath))
                {
                    string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"blue\"/></svg>";
                    System.IO.File.WriteAllText(svgPath, svgContent);
                }

                // Load the SVG document
                var document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

                // Configure image save options for TIFF
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
                options.Compression = Aspose.Html.Rendering.Image.Compression.None;
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;

                // Create an image device targeting the TIFF file
                var device = new Aspose.Html.Rendering.Image.ImageDevice(options, tiffPath);

                // Render the SVG to the image device (TIFF)
                var renderer = new Aspose.Html.Rendering.SvgRenderer();
                renderer.Render(device, document);

                System.Console.WriteLine("SVG has been rendered to TIFF successfully: " + tiffPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}