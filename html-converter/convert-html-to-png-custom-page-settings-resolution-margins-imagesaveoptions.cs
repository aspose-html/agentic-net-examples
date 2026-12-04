// Convert HTML to PNG while applying custom page settings such as resolution and margins using ImageSaveOptions.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "input.html";
            string outputPath = "output.png";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><body><h1>Hello World</h1></body></html>");
            }

            // Configure image save options (PNG format, resolution, margins)
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            // Set page size and uniform margins (0.5 inches)
            var pageSize = new Aspose.Html.Drawing.Size(800, 600);
            var marginLength = Aspose.Html.Drawing.Unit.FromInches(0.5);
            var page = new Aspose.Html.Drawing.Page(pageSize, new Aspose.Html.Drawing.Margin(marginLength));
            options.PageSetup.AnyPage = page;

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}