// Configure PdfSaveOptions to set a custom document title metadata based on the source MHTML filename.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.pdf";

            // Derive document title from the source MHTML filename
            string title = System.IO.Path.GetFileNameWithoutExtension(inputPath);

            // Open the MHTML file as a stream
            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                // Configure PDF save options with custom title metadata
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                options.DocumentInfo.Title = title;

                // Convert MHTML to PDF
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}