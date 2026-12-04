// Convert HTML to GIF animation by rendering each page to separate frames using ImageDevice settings.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file path
            string htmlPath = "sample.html";
            // Output GIF file path
            string outputPath = "output.gif";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head>
    <style>
        .page { width: 800px; height: 600px; page-break-after: always; display: flex; align-items: center; justify-content: center; font-size: 48px; }
        .page1 { background-color: lightcoral; }
        .page2 { background-color: lightseagreen; }
    </style>
</head>
<body>
    <div class='page page1'>Page 1</div>
    <div class='page page2'>Page 2</div>
</body>
</html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Configure image save options for GIF animation
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            options.UseAntialiasing = false;
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(800, 600),
                new Aspose.Html.Drawing.Margin(0));

            // Convert HTML to animated GIF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine($"Conversion completed. GIF saved to: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}