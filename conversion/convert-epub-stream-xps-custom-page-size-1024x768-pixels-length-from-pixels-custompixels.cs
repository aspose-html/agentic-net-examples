// Convert an EPUB stream to XPS with custom page size 1024 by 768 pixels using Length.FromPixels, saving to CustomPixels.xps.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "CustomPixels.xps";

            using (Stream stream = File.OpenRead(inputPath))
            {
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page()
                {
                    Size = new Aspose.Html.Drawing.Size(
                        Aspose.Html.Drawing.Length.FromPixels(1024),
                        Aspose.Html.Drawing.Length.FromPixels(768))
                };

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to XPS.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}