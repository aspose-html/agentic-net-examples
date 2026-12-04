// Load sample.html, disable UseAntialiasing and set Css.MediaType to Print, then save PNG as no_aa_css.png.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string outputPath = "no_aa_css.png";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(htmlPath))
            {
                System.IO.File.WriteAllText(htmlPath,
                    "<!DOCTYPE html><html><head><style>body{font-size:20px;}</style></head><body><p>Hello, Aspose!</p></body></html>");
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Configure image save options
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.UseAntialiasing = false;
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}