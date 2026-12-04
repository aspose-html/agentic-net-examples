// Load HTML from file, set HorizontalResolution and VerticalResolution to 200, and save to doubleRes.gif.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define paths
            string htmlPath = "input.html";
            string outputPath = "doubleRes.gif";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(htmlPath))
            {
                System.IO.File.WriteAllText(htmlPath, "<html><body><h1>Hello World</h1></body></html>");
            }

            // Configure image options
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;

            // Load document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Convert
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}