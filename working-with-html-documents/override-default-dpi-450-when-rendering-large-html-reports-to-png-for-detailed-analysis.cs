// Override default DPI to 450 when rendering large HTML reports to PNG for detailed analysis.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><h1>Sample Report</h1><p>Large report content...</p></body></html>");
            }

            string htmlContent = File.ReadAllText(inputPath);
            string baseUri = new Uri(Path.GetFullPath(inputPath)).AbsoluteUri;

            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.HorizontalResolution = 450;
            options.VerticalResolution = 450;

            string outputPath = "report.png";
            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, options, outputPath);

            Console.WriteLine($"Image saved to {outputPath} with DPI 450.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}