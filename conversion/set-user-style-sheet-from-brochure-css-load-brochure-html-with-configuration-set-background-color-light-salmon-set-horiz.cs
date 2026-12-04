// Set IUserAgentService.UserStyleSheet to CSS text read from supplied brochure.css, load brochure.html with that Configuration, and set BackgroundColor to LightSalmon, set HorizontalResolution to 210 DPI, convert and save salmon_210.xps.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "brochure.html";
            string cssPath = "brochure.css";

            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<html><head></head><body><h1>Sample</h1></body></html>");
            }
            if (!File.Exists(cssPath))
            {
                File.WriteAllText(cssPath, "body { font-family: Arial; }");
            }

            string cssContent = File.ReadAllText(cssPath);

            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgent = configuration.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgent.UserStyleSheet = cssContent;

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration);

            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
            options.BackgroundColor = System.Drawing.Color.LightSalmon;
            options.HorizontalResolution = 210;
            options.VerticalResolution = 210;

            string outputPath = "salmon_210.xps";

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}