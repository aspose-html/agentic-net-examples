// Convert MHTML to DOCX with default options and custom output file name "final_document.docx".

using System;
using System.IO;

class Program
{
    static void Main()
    {
        string inputPath = "sample.mhtml";
        string outputPath = "final_document.docx";

        try
        {
            if (!File.Exists(inputPath))
            {
                // Create a minimal placeholder MHTML file
                File.WriteAllText(inputPath, "From: <test@example.com>\nSubject: Test\n\n<html><body>Sample</body></html>");
            }

            using (FileStream stream = File.OpenRead(inputPath))
            {
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, new Aspose.Html.Saving.DocSaveOptions(), outputPath);
            }

            Console.WriteLine("Conversion completed successfully. Output: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}