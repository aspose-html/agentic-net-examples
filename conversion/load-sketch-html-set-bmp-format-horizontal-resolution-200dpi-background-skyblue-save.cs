// Load sketch.html using HTMLDocument, set format to BMP, set HorizontalResolution to 200 DPI, set BackgroundColor to SkyBlue, convert and save skyblue_200.bmp.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string documentPath = "sketch.html";
            string savePath = "skyblue_200.bmp";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(documentPath))
            {
                System.IO.File.WriteAllText(documentPath, "<html><body><h1>Sample</h1></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);

            // Configure image save options
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;
            options.BackgroundColor = System.Drawing.Color.SkyBlue;

            // Convert HTML to BMP image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}