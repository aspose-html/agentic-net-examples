// Adjust ImageSaveOptions.HorizontalResolution to 150 DPI and VerticalResolution to 150 DPI, then convert EPUB to PNG.

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "sample.epub");
            string outputPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "output.png");

            if (!System.IO.File.Exists(inputPath))
            {
                using (var placeholder = System.IO.File.Create(inputPath))
                {
                }
            }

            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
                options.HorizontalResolution = 150;
                options.VerticalResolution = 150;

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            System.Console.WriteLine("EPUB converted to PNG successfully. Output: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}