// Save each downloaded external SVG file to the output folder with .svg extension.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing an external SVG reference
            string htmlContent = "<html><body><img src=\"https://upload.wikimedia.org/wikipedia/commons/0/02/SVG_logo.svg\" /></body></html>";

            // Output folder for downloaded resources
            string outputFolder = "output";
            Directory.CreateDirectory(outputFolder);

            // Base URI for the HTML content
            Aspose.Html.Url baseUri = new Aspose.Html.Url("about:blank");

            // Load HTML content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Save all linked resources (including SVG files) to the output folder
            document.Save(new Aspose.Html.Saving.ResourceHandlers.FileSystemResourceHandler(outputFolder));

            // List saved SVG files
            string[] svgFiles = Directory.GetFiles(outputFolder, "*.svg", SearchOption.AllDirectories);
            foreach (string file in svgFiles)
            {
                Console.WriteLine("Saved SVG: " + file);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}