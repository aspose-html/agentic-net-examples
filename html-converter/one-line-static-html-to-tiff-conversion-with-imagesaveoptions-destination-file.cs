// Perform a one‑line static conversion of HTML string to TIFF by providing ImageSaveOptions and destination file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><h1>Hello, TIFF!</h1></body></html>";
            Aspose.Html.Converters.Converter.ConvertHTML(
                new Aspose.Html.HTMLDocument(html, "about:blank"),
                new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff),
                "output.tiff");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}