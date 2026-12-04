// Convert EPUB to DOCX with custom resolution 350 dpi and Css.MediaType set to Print, saving to Res350.docx.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "Res350.docx";

            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
                options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;
                options.HorizontalResolution = 350;
                options.VerticalResolution = 350;

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}