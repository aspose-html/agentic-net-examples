// Integrate the conversion library into an ASP.NET MVC application for on‑demand website rendering.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.mhtml";
            string outputPath = "output.docx";

            using (Stream stream = File.OpenRead(sourcePath))
            {
                byte[] docxBytes = ConvertMhtmlToDocxBytes(stream);
                File.WriteAllBytes(outputPath, docxBytes);
                Console.WriteLine($"Conversion completed. DOCX saved to {outputPath}");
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
        Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
        Aspose.Html.Converters.Converter.ConvertMHTML(inputStream, options, tempDocxPath);
        return File.ReadAllBytes(tempDocxPath);
    }
}