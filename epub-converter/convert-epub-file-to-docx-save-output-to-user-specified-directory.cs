// Convert an EPUB file to DOCX and save the output to a user‑specified directory.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Path to the source EPUB file (replace with an actual file path as needed)
            string sourcePath = "sample.epub";

            // Prepare the output directory and file path
            string outputDirectory = "output";
            System.IO.Directory.CreateDirectory(outputDirectory);
            string outputPath = System.IO.Path.Combine(outputDirectory, "result.docx");

            // Create DOCX save options
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

            // Perform the conversion
            Aspose.Html.Converters.Converter.ConvertEPUB(sourcePath, options, outputPath);

            Console.WriteLine("EPUB successfully converted to DOCX:");
            Console.WriteLine(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}