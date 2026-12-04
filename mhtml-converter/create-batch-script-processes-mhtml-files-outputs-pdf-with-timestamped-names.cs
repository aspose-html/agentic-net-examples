// Create a batch script that processes all MHTML files in a directory and outputs PDFs with timestamped names.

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
            // Specify the folder containing MHTML files.
            // Change this path as needed.
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "MhtmlFiles");
            ConvertMhtmlFilesInFolder(folderPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static void ConvertMhtmlFilesInFolder(string folderPath)
    {
        if (!Directory.Exists(folderPath))
        {
            Console.WriteLine("Folder does not exist: " + folderPath);
            return;
        }

        string[] mhtmlFiles = Directory.GetFiles(folderPath, "*.mhtml");
        if (mhtmlFiles.Length == 0)
        {
            Console.WriteLine("No MHTML files found in folder: " + folderPath);
            return;
        }

        foreach (string mhtmlPath in mhtmlFiles)
        {
            try
            {
                using (FileStream stream = File.OpenRead(mhtmlPath))
                {
                    // Prepare PDF save options.
                    PdfSaveOptions options = new PdfSaveOptions();

                    // Build output PDF file name with timestamp.
                    string fileNameWithoutExt = Path.GetFileNameWithoutExtension(mhtmlPath);
                    string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                    string outputFileName = $"{fileNameWithoutExt}_{timestamp}.pdf";
                    string outputPath = Path.Combine(folderPath, outputFileName);

                    // Perform conversion.
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);

                    Console.WriteLine($"Converted: {Path.GetFileName(mhtmlPath)} -> {outputFileName}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to convert '{Path.GetFileName(mhtmlPath)}': {ex.Message}");
            }
        }
    }
}