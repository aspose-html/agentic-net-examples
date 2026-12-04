// Develop a Windows service that monitors a folder for new MHTML files and converts them to PDF.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string folderPath = @"C:\Temp\MhtmlFolder";
            ConvertMhtmlFilesInFolder(folderPath);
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
                    var options = new Aspose.Html.Saving.PdfSaveOptions();
                    string pdfPath = Path.ChangeExtension(mhtmlPath, ".pdf");
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, pdfPath);
                    Console.WriteLine($"Converted: {pdfPath}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to convert '{mhtmlPath}': {ex.Message}");
            }
        }
    }
}