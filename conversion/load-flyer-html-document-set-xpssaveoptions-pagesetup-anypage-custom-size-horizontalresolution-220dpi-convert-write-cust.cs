// Load flyer.html using HTMLDocument, set XpsSaveOptions PageSetup.AnyPage to custom size, set HorizontalResolution to 220 DPI, convert and write custom_220.xps.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "flyer.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Flyer</title></head><body><h1>Sample Flyer</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var options = new Aspose.Html.Saving.XpsSaveOptions();
            options.HorizontalResolution = 220;

            var size = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Length.FromInches(8f),
                Aspose.Html.Drawing.Length.FromInches(10f));
            var margin = new Aspose.Html.Drawing.Margin(0, 0, 0, 0);
            var page = new Aspose.Html.Drawing.Page(size, margin);
            options.PageSetup.AnyPage = page;

            string outputPath = "custom_220.xps";

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}