// Convert an EPUB file to PDF using Converter.ConvertEPUB with PdfSaveOptions.

class Program
{
    static void Main()
    {
        try
        {
            string inputFile = "sample.epub";
            if (!System.IO.File.Exists(inputFile))
            {
                System.Console.WriteLine("Input EPUB file not found: " + inputFile);
                return;
            }

            string outputFile = System.IO.Path.Combine("output", "result.pdf");
            string outputDir = System.IO.Path.GetDirectoryName(outputFile);
            if (!System.IO.Directory.Exists(outputDir))
                System.IO.Directory.CreateDirectory(outputDir);

            using (System.IO.Stream stream = System.IO.File.OpenRead(inputFile))
            {
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputFile);
            }

            System.Console.WriteLine("EPUB converted to PDF successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}