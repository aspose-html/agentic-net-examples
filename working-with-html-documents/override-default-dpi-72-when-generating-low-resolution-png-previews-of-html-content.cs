// Override default DPI to 72 when generating low‑resolution PNG previews of HTML content.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "preview.png";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<html><body><h1>Hello World</h1></body></html>");
            }

            // Load HTML content and determine base URI
            string htmlContent = System.IO.File.ReadAllText(inputPath);
            string baseUri = new System.Uri(System.IO.Path.GetFullPath(inputPath)).AbsoluteUri;

            // Configure image save options with 72 DPI
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.HorizontalResolution = 72;
            options.VerticalResolution = 72;

            // Convert HTML to low‑resolution PNG preview
            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, options, outputPath);

            Console.WriteLine($"PNG preview saved to: {outputPath}");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}