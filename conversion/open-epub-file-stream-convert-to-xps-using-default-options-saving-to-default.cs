// Open an EPUB file stream and convert it to XPS using default XpsSaveOptions, saving to Default.xps.

class Program
{
    static void Main()
    {
        string inputPath = "sample.epub";
        string outputPath = "Default.xps";

        System.IO.Stream stream = null;
        try
        {
            stream = System.IO.File.OpenRead(inputPath);
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
            Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            System.Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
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