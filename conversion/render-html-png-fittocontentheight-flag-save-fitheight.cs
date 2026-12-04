// Render HTML to PNG using FitToContentHeight flag and save as fitheight.png.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal HTML file as input
            string inputPath = "sample.html";
            System.IO.File.WriteAllText(inputPath, "<html><body><h1>Hello World</h1><p>This is a test.</p></body></html>");

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure rendering options to fit content height
            Aspose.Html.Rendering.Image.ImageRenderingOptions renderingOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            renderingOptions.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.FitToContentHeight;

            // Render to PNG file
            string outputPath = "fitheight.png";
            Aspose.Html.Rendering.Image.ImageDevice device = new Aspose.Html.Rendering.Image.ImageDevice(renderingOptions, outputPath);
            document.RenderTo(device);

            Console.WriteLine("HTML rendered to PNG with FitToContentHeight: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}