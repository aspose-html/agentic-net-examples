// Convert supplied local HTML to PDF with a supplied low JpegQuality setting for JPEG-compressed images.

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlPath = "input.html";
            string outputPath = "output.pdf";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1><img src=\"https://via.placeholder.com/150\" alt=\"Sample Image\"/></body></html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            var options = new Aspose.Html.Saving.PdfSaveOptions();
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;
            options.JpegQuality = 30; // low JPEG quality
            options.BackgroundColor = System.Drawing.Color.White;

            var document = new Aspose.Html.HTMLDocument(htmlPath);
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}