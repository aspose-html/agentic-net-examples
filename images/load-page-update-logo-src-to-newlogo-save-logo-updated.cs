// Load page.html, update src attribute of logo image to 'newlogo.png', and save logo_updated.html.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "logo_updated.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <img id='logo' src='oldlogo.png' alt='Logo' />
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the first <img> element (assumed to be the logo)
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");
            if (images.Length > 0)
            {
                Aspose.Html.HTMLImageElement img = images[0] as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    img.SetAttribute("src", "newlogo.png");
                }
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine($"Image source updated and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}