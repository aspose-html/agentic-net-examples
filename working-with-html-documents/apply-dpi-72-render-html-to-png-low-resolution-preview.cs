// Apply a DPI of 72 when rendering HTML to PNG for low‑resolution preview generation.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            if (!System.IO.File.Exists(htmlPath))
            {
                System.IO.File.WriteAllText(htmlPath, "<html><body><h1>Hello, Aspose!</h1></body></html>");
            }

            string htmlContent = System.IO.File.ReadAllText(htmlPath);
            string baseUri = new System.Uri(System.IO.Path.GetFullPath(htmlPath)).AbsoluteUri;
            string outputPath = "output.png";

            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.HorizontalResolution = 72;
            options.VerticalResolution = 72;

            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, options, outputPath);
            Console.WriteLine("PNG saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}