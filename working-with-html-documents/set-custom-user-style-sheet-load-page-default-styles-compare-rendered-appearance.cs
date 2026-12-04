// Set custom user style sheet, load a page with default styles, and compare rendered appearance.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html;
using Aspose.Html.Services;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string inputPath = "sample.html";
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><p>Hello World</p></body></html>";
            File.WriteAllText(inputPath, htmlContent);

            // Prepare custom CSS
            string cssContent = "p { color: red; background-color: yellow; }";

            // Output PDF paths
            string outputPathDefault = "default.pdf";
            string outputPathCustom = "custom.pdf";

            // Load document with default styles
            Aspose.Html.Configuration configDefault = new Aspose.Html.Configuration();
            Aspose.Html.HTMLDocument docDefault = new Aspose.Html.HTMLDocument(inputPath, configDefault);
            Aspose.Html.Saving.PdfSaveOptions optionsDefault = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(docDefault, optionsDefault, outputPathDefault);

            // Load document with custom user style sheet
            Aspose.Html.Configuration configCustom = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgent = configCustom.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgent.UserStyleSheet = cssContent;
            Aspose.Html.HTMLDocument docCustom = new Aspose.Html.HTMLDocument(inputPath, configCustom);
            Aspose.Html.Saving.PdfSaveOptions optionsCustom = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(docCustom, optionsCustom, outputPathCustom);

            Console.WriteLine("Conversion completed. Files saved:");
            Console.WriteLine(outputPathDefault);
            Console.WriteLine(outputPathCustom);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}