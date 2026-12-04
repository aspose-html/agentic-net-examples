// Using supplied local HTML, create internal CSS using -aspose- functions to display page numbers in header, render PDF.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.pdf";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>");
            }

            var config = Aspose.Html.Configuration.Create();
            var userAgentService = (Aspose.Html.Services.IUserAgentService)config.GetService(
                typeof(Aspose.Html.Services.IUserAgentService));
            userAgentService.UserStyleSheet = "@page { @top-center { content: counter(page); } }";

            var document = new Aspose.Html.HTMLDocument(inputPath, config);
            var options = new Aspose.Html.Saving.PdfSaveOptions();

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("PDF generated at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}