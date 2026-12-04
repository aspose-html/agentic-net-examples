// Load an EPUB file via FileStream and convert it to PDF using default PdfSaveOptions, saving epubToPdf.pdf.

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "epubToPdf.pdf";

            if (!System.IO.File.Exists(inputPath))
            {
                System.Console.WriteLine($"Input file '{inputPath}' not found.");
                return;
            }

            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            System.Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}