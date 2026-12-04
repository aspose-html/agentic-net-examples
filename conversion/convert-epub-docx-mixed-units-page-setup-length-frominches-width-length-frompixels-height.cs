// Convert EPUB to DOCX with mixed units page setup using Length.FromInches for width and Length.FromPixels for height, saving to MixedUnits.docx.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "MixedUnits.docx";

            if (!File.Exists(inputPath))
            {
                // Create a placeholder EPUB file (empty content for demonstration)
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            using (Stream stream = File.OpenRead(inputPath))
            {
                DocSaveOptions options = new DocSaveOptions();
                options.PageSetup.AnyPage = new Page(
                    new Size(
                        Length.FromInches(6),      // width in inches
                        Length.FromPixels(800)     // height in pixels
                    )
                );

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to DOCX with mixed page units.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}