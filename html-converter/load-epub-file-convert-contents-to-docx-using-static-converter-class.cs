// Load an EPUB file and convert its contents to DOCX using the static Converter class.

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
            string sourcePath = "sample.epub";
            string outputPath = "output.docx";

            // Ensure the input file exists (optional minimal placeholder)
            if (!File.Exists(sourcePath))
            {
                // Create an empty file as a placeholder; real conversion requires a valid EPUB.
                File.WriteAllBytes(sourcePath, new byte[0]);
            }

            DocSaveOptions options = new DocSaveOptions();
            Aspose.Html.Converters.Converter.ConvertEPUB(sourcePath, options, outputPath);
            System.Console.WriteLine("EPUB has been converted to DOCX successfully.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}