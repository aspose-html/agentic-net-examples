// Configure Configuration with CharSet ISO-8859-1, load encoding.html, convert to PNG, save encoding.png.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "encoding.html";
            string outputPath = "encoding.png";

            if (!System.IO.File.Exists(htmlPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><meta charset=\"ISO-8859-1\"><title>Test</title></head><body><p>Sample with ISO-8859-1 characters: ñ ß ø</p></body></html>";
                System.IO.File.WriteAllText(htmlPath, htmlContent, System.Text.Encoding.GetEncoding("ISO-8859-1"));
            }

            var configuration = new Aspose.Html.Configuration(); // Charset setting not available in API
            var document = new Aspose.Html.HTMLDocument(htmlPath, configuration);
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}