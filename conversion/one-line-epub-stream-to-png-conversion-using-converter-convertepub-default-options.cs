// Perform a one-line conversion of an EPUB stream to PNG by calling static Converter.ConvertEPUB with default options.

using System;

class Program
{
    static void Main()
    {
        try
        {
            using (System.IO.Stream stream = System.IO.File.OpenRead("sample.epub"))
            {
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, "output.png");
            }
            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}