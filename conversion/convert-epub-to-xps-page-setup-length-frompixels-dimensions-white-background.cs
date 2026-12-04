// Convert EPUB to XPS with PageSetup defined using Length.FromPixels for both dimensions and white background, saving to PixelsWhiteBg.xps.

using System;

class Program
{
    static void Main()
    {
        System.IO.Stream stream = null;
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "PixelsWhiteBg.xps";

            // Create a placeholder EPUB file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllBytes(inputPath, new byte[0]);
            }

            stream = System.IO.File.OpenRead(inputPath);

            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromPixels(800),
                    Aspose.Html.Drawing.Length.FromPixels(600)
                )
            );
            options.BackgroundColor = System.Drawing.Color.White;

            Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            if (stream != null)
            {
                stream.Dispose();
            }
        }
    }
}