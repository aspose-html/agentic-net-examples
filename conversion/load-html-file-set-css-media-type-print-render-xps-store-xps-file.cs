// Load HTML file, set RenderingOptions.Css.MediaType Print, render to XPS, and store XPS file.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string xpsPath = "output.xps";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Configure XPS save options and set CSS media type to Print
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

            // Convert HTML to XPS
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, xpsPath);

            System.Console.WriteLine("Conversion completed successfully. XPS saved to: " + xpsPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}