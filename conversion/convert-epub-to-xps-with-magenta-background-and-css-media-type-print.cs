// Convert EPUB to XPS with BackgroundColor magenta and Css.MediaType set to Print, saving to MagentaBg.xps.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input EPUB file path
            string inputPath = "sample.epub";
            // Output XPS file path
            string outputPath = "MagentaBg.xps";

            // Open the EPUB file stream
            System.IO.Stream stream = System.IO.File.OpenRead(inputPath);

            // Configure XPS save options
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
            options.BackgroundColor = System.Drawing.Color.Magenta;
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

            // Perform conversion
            Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);

            System.Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}