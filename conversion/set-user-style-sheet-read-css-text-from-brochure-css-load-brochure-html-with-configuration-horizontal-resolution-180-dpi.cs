// Set IUserAgentService.UserStyleSheet to CSS text read from supplied brochure.css, load brochure.html with that Configuration, and set HorizontalResolution to 180 DPI, convert to XPS, and save css_180.xps.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string cssPath = "brochure.css";
            string htmlPath = "brochure.html";
            string outputPath = "css_180.xps";

            if (!File.Exists(cssPath))
            {
                File.WriteAllText(cssPath, "body { font-family: Arial; }");
            }
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            string cssContent = File.ReadAllText(cssPath);

            using (Aspose.Html.Configuration config = new Aspose.Html.Configuration())
            {
                Aspose.Html.Services.IUserAgentService userAgent = config.GetService<Aspose.Html.Services.IUserAgentService>();
                userAgent.UserStyleSheet = cssContent;

                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, config);

                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                options.HorizontalResolution = 180;

                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}