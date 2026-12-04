// Convert EPUB to XPS with HorizontalResolution 400 dpi and VerticalResolution 300 dpi, saving to H400V300.xps.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "H400V300.xps";

            System.IO.Stream stream = System.IO.File.OpenRead(inputPath);
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
            options.HorizontalResolution = 400;
            options.VerticalResolution = 300;

            Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            stream.Dispose();
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}