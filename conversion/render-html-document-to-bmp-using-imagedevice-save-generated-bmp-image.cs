// Render an HTML document to BMP using ImageDevice and save the generated BMP image file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            System.IO.File.WriteAllText(htmlPath, "<html><body><h1>Hello, BMP!</h1></body></html>");

            using (var document = new Aspose.Html.HTMLDocument(htmlPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, "output.bmp");
            }

            Console.WriteLine("BMP image saved successfully.");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}