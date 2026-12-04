// Open an MHTML source stream and generate a DOCX file by applying DocSaveOptions, writing result.docx.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "result.docx";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "Dummy MHTML content");
            }

            using (Stream stream = File.OpenRead(inputPath))
            {
                DocSaveOptions options = new DocSaveOptions();
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}