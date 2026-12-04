// Instantiate ImageRenderingOptions, set both resolutions to 96, render HTML to PNG, then save as lowres_render.png.

public class Program
{
    public static void Main()
    {
        try
        {
            // Create a simple HTML file
            string htmlPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "sample.html");
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            System.IO.File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Configure image save options with 96 DPI
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;

            // Convert HTML to PNG
            string outputPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "lowres_render.png");
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            System.Console.WriteLine("Image saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}