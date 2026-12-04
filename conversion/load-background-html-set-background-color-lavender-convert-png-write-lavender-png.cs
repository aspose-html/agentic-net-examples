// Load background.html using HTMLDocument, set BackgroundColor to Lavender, convert to PNG, and write lavender.png.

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
            string htmlPath = "background.html";
            string outputPath = "lavender.png";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>");
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Set the body background color to Lavender
            HTMLElement body = (HTMLElement)document.GetElementsByTagName("body")[0];
            body.Style.BackgroundColor = "Lavender";

            // Configure image save options for PNG
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Png);
            options.BackgroundColor = System.Drawing.Color.Lavender;

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}