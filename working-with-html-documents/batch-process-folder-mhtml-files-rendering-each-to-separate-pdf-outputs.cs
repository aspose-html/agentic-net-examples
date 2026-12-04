// Batch process a folder of MHTML files, rendering each to separate PDF outputs.

using System;
using System.IO;
using Aspose.Html.Net;

class Program
{
    static void Main()
    {
        try
        {
            string inputDir = "MhtmlFolder";
            ConvertMhtmlFilesInFolder(inputDir);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void ConvertMhtmlFilesInFolder(string folderPath)
    {
        if (!Directory.Exists(folderPath))
        {
            Console.WriteLine($"Folder does not exist: {folderPath}");
            return;
        }

        string[] mhtmlFiles = Directory.GetFiles(folderPath, "*.mhtml");
        foreach (string mhtmlPath in mhtmlFiles)
        {
            try
            {
                using (FileStream stream = File.OpenRead(mhtmlPath))
                {
                    Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                    string outputPath = Path.ChangeExtension(mhtmlPath, ".pdf");
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                    Console.WriteLine($"Converted: {outputPath}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to convert '{mhtmlPath}': {ex.Message}");
            }
        }
    }
}