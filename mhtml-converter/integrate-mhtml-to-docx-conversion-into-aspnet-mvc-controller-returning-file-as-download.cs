// Integrate MHTML to DOCX conversion into an ASP.NET MVC controller returning the file as a download.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            const string inputPath = "sample.mhtml";
            const string outputPath = "output.docx";

            using (Stream mhtmlStream = File.OpenRead(inputPath))
            {
                byte[] docxBytes = ConvertMhtmlToDocxBytes(mhtmlStream);
                File.WriteAllBytes(outputPath, docxBytes);
                Console.WriteLine($"Conversion completed. Output saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static byte[] ConvertMhtmlToDocxBytes(Stream inputStream)
    {
        string tempDocxPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".docx");
        var options = new Aspose.Html.Saving.DocSaveOptions();
        Aspose.Html.Converters.Converter.ConvertMHTML(inputStream, options, tempDocxPath);
        return File.ReadAllBytes(tempDocxPath);
    }
}