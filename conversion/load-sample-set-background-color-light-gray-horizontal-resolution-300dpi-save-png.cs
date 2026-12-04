// Load sample.html, set BackgroundColor to light gray and HorizontalResolution to 300 DPI, then save PNG as bg_gray_300dpi.png.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string documentPath = "sample.html";
            string savePath = "bg_gray_300dpi.png";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(documentPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(documentPath, sampleContent);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);

            // Configure image save options
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.BackgroundColor = System.Drawing.Color.LightGray;
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}