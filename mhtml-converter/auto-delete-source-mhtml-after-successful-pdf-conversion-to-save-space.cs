// Implement a feature that automatically deletes source MHTML files after successful conversion to PDF to save space.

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
            string folderPath = "MhtmlFiles";
            // Ensure the folder exists; create a sample file if needed
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
                // Create a minimal sample MHTML file
                string samplePath = Path.Combine(folderPath, "sample.mhtml");
                File.WriteAllText(samplePath, "<!-- Sample MHTML content -->");
            }

            ConvertMhtmlFilesInFolder(folderPath);
            Console.WriteLine("Note: PDF text extraction requires a separate validated PDF parsing library if such a library is not available in the current project.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void ConvertMhtmlFilesInFolder(string folderPath)
    {
        string[] mhtmlFiles = Directory.GetFiles(folderPath, "*.mhtml");
        foreach (string mhtmlPath in mhtmlFiles)
        {
            string pdfPath = Path.ChangeExtension(mhtmlPath, ".pdf");
            try
            {
                using (FileStream stream = File.OpenRead(mhtmlPath))
                {
                    PdfSaveOptions options = new PdfSaveOptions();
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, pdfPath);
                }

                // Delete the source MHTML file after successful conversion
                File.Delete(mhtmlPath);
                Console.WriteLine($"Converted and deleted: {Path.GetFileName(mhtmlPath)} -> {Path.GetFileName(pdfPath)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to convert '{Path.GetFileName(mhtmlPath)}': {ex.Message}");
            }
        }
    }
}