// Convert EPUB to DOCX using default DocSaveOptions and specify output path with a subfolder, saving to Subfolder/CombinedPath.docx.

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "input.epub";
            string outputDir = "Subfolder";
            System.IO.Directory.CreateDirectory(outputDir);
            string outputPath = System.IO.Path.Combine(outputDir, "CombinedPath.docx");
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            Aspose.Html.Converters.Converter.ConvertEPUB(sourcePath, options, outputPath);
            System.Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}