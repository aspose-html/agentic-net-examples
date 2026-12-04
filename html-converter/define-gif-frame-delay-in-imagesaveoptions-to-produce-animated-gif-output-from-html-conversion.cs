// Define GIF frame delay in ImageSaveOptions to produce animated GIF output from HTML conversion.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML and output GIF paths
            string htmlPath = "sample.html";
            string outputPath = "animated.gif";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head>
    <title>Animated GIF Sample</title>
    <style>
        body { margin:0; }
        img { width:200px; height:200px; }
    </style>
</head>
<body>
    <img src='https://via.placeholder.com/200/FF0000/FFFFFF?text=1' />
    <img src='https://via.placeholder.com/200/00FF00/FFFFFF?text=2' />
    <img src='https://via.placeholder.com/200/0000FF/FFFFFF?text=3' />
</body>
</html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Configure image save options for GIF format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);

            // Note: Specific GIF frame delay settings are not exposed in the current API.
            // The conversion will use default timing for the animated GIF.

            // Convert HTML to animated GIF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine($"Animated GIF saved to: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}