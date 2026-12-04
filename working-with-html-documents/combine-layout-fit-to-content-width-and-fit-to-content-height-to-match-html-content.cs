// Combine PageLayoutOptions.FitToContentWidth and FitToContentHeight to match both width and height to HTML content.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string currentDir = System.IO.Directory.GetCurrentDirectory();
            string inputPath = System.IO.Path.Combine(currentDir, "sample.html");
            string outputPath = System.IO.Path.Combine(currentDir, "output.jpg");

            if (!System.IO.File.Exists(inputPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1><p>This is a sample HTML content.</p></body></html>";
                System.IO.File.WriteAllText(inputPath, htmlContent);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var options = new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.FitToContentWidth | Aspose.Html.Rendering.PageLayoutOptions.FitToContentHeight;

            var device = new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath);
            document.RenderTo(device);

            System.Console.WriteLine("Image rendered successfully to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}