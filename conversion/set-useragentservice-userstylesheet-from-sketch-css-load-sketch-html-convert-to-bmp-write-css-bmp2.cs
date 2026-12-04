// Set IUserAgentService.UserStyleSheet to CSS text read from supplied sketch.css, load sketch.html with that Configuration, and convert to BMP, and write css_bmp2.bmp.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string cssPath = "sketch.css";
            string htmlPath = "sketch.html";
            string outputPath = "css_bmp2.bmp";

            string cssContent = System.IO.File.ReadAllText(cssPath);

            using (Aspose.Html.Configuration config = new Aspose.Html.Configuration())
            {
                Aspose.Html.Services.IUserAgentService uaService = config.GetService<Aspose.Html.Services.IUserAgentService>();
                uaService.UserStyleSheet = cssContent;

                Aspose.Html.Saving.ImageSaveOptions imgOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);

                Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, config, imgOptions, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}