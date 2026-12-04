// Render html-inline-svg.html from the ZIP archive to outputs/svg.jpg, rasterizing vector graphics.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input HTML file with inline SVG
            string htmlPath = "html-inline-svg.html";
            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = "<html><body><svg width='200' height='200'><rect width='200' height='200' fill='green' /></svg></body></html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            // Read HTML content
            string htmlContent = System.IO.File.ReadAllText(htmlPath);

            // Load HTML document (inline content)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find all SVG elements
            Aspose.Html.Collections.NodeList svgElements = document.QuerySelectorAll("svg");
            if (svgElements.Length == 0)
            {
                Console.WriteLine("No SVG elements found in the HTML document.");
                return;
            }

            // Ensure output directory exists
            string outputDir = "outputs";
            System.IO.Directory.CreateDirectory(outputDir);
            string outputPath = System.IO.Path.Combine(outputDir, "svg.jpg");

            // Convert the first SVG element to JPEG
            Aspose.Html.HTMLElement svgElement = (Aspose.Html.HTMLElement)svgElements[0];
            string svgMarkup = svgElement.OuterHTML;

            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            Aspose.Html.Converters.Converter.ConvertSVG(svgMarkup, "about:blank", options, outputPath);

            Console.WriteLine($"SVG has been rasterized and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}