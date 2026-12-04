// Convert an HTML string to PNG by invoking the PNG conversion workflow without creating an HTMLDocument object.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            string baseUri = "about:blank";
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            string outputPath = "output.png";

            Aspose.Html.Converters.Converter.ConvertHTML(html, baseUri, options, outputPath);

            Console.WriteLine("HTML has been successfully converted to PNG: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}