// Load diagram.html using HTMLDocument, set format to BMP, set BackgroundColor to Olive, enable UseAntialiasing, convert and save olive_aa.bmp.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "diagram.html";
            string outputPath = "olive_aa.bmp";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<html><body><h1>Sample Diagram</h1></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure image save options
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.UseAntialiasing = true;
            options.BackgroundColor = System.Drawing.Color.Olive;

            // Convert and save the image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}