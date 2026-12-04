// Convert an EPUB stream to PDF using default Converter options.

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputDir = "output";
            string outputPath = System.IO.Path.Combine(outputDir, "sample.pdf");

            if (!System.IO.File.Exists(inputPath))
            {
                System.Console.WriteLine($"Input EPUB file not found: {inputPath}");
                return;
            }

            System.IO.Directory.CreateDirectory(outputDir);

            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            System.Console.WriteLine($"EPUB converted to PDF successfully: {outputPath}");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}