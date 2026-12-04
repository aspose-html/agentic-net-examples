// Load HTML string, configure ImageRenderingOptions.Format to Png, set UseAntialiasing true, render PNG, and save.

class Program
{
    static void Main()
    {
        try
        {
            // Define HTML content
            string htmlContent = "<html><body><h1>Hello, Aspose!</h1></body></html>";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure image save options for PNG with antialiasing
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.UseAntialiasing = true;

            // Define output file path
            string outputPath = "output.png";

            // Convert HTML document to PNG image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            System.Console.WriteLine("PNG image saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}