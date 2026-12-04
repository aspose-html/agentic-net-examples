// Convert an EPUB stream to XPS with custom background color using rendering options.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        string inputPath = "sample.epub";
        string outputPath = "output.xps";

        Stream inputStream = null;
        try
        {
            inputStream = File.OpenRead(inputPath);
            XpsSaveOptions options = new XpsSaveOptions();
            options.BackgroundColor = System.Drawing.Color.LightGray;

            Aspose.Html.Converters.Converter.ConvertEPUB(inputStream, options, outputPath);
            Console.WriteLine("EPUB successfully converted to XPS.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Conversion failed: " + ex.Message);
        }
        finally
        {
            if (inputStream != null)
                inputStream.Dispose();
        }
    }
}