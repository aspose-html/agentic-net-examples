// Load flyer.html using HTMLDocument, set XpsSaveOptions BackgroundColor to MintCream, set VerticalResolution to 220 DPI, convert and save mint_220.xps.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string documentPath = "flyer.html";
            string savePath = "mint_220.xps";

            // Ensure the input HTML file exists; create a minimal sample if not
            if (!System.IO.File.Exists(documentPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Flyer</title></head><body><h1>Sample Flyer</h1><p>This is a sample flyer.</p></body></html>";
                System.IO.File.WriteAllText(documentPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);

            // Configure XPS save options
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
            options.BackgroundColor = System.Drawing.Color.MintCream;
            options.VerticalResolution = 220;

            // Convert and save to XPS
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            System.Console.WriteLine("Conversion completed successfully. Output saved to: " + savePath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}