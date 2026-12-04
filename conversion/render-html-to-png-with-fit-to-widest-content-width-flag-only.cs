// Render HTML to PNG with FitToWidestContentWidth flag only and save as widest.png.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare sample HTML file
            string htmlPath = "sample.html";
            string htmlContent = "<html><body><h1>Hello World</h1></body></html>";
            System.IO.File.WriteAllText(htmlPath, htmlContent);

            // Output image path
            string outputPath = "widest.png";

            // Load HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
            {
                // Set rendering options with FitToWidestContentWidth
                Aspose.Html.Rendering.Image.ImageRenderingOptions options =
                    new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
                options.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.FitToWidestContentWidth;

                // Create image device and render
                using (Aspose.Html.Rendering.Image.ImageDevice device =
                    new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath))
                {
                    document.RenderTo(device);
                }
            }

            System.Console.WriteLine("Rendering completed. Image saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}