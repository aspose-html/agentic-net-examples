// Perform a one‑line static conversion of HTML string to PNG by calling Converter.ConvertHTML with ImageSaveOptions.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><h1>Hello, World!</h1></body></html>";
            string outputPath = "output.png";
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            Aspose.Html.Converters.Converter.ConvertHTML(html, "about:blank", options, outputPath);
            Console.WriteLine($"HTML has been converted to PNG and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}