// Write a script that archives original MHTML files after successful conversion to DOCX.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string sourcePath = "sample.mhtml";
            string outputPath = "converted.docx";
            string archiveDirectory = "archive";
            string archivedPath = Path.Combine(archiveDirectory, Path.GetFileName(sourcePath));

            // Ensure a minimal MHTML file exists
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<html><body><p>Hello MHTML</p></body></html>");
            }

            // Ensure archive directory exists
            if (!Directory.Exists(archiveDirectory))
            {
                Directory.CreateDirectory(archiveDirectory);
            }

            // Convert MHTML to DOCX
            using (Stream inputStream = File.OpenRead(sourcePath))
            {
                Aspose.Html.Saving.DocSaveOptions saveOptions = new Aspose.Html.Saving.DocSaveOptions();
                Aspose.Html.Converters.Converter.ConvertMHTML(inputStream, saveOptions, outputPath);
            }

            // Archive original MHTML file
            if (File.Exists(archivedPath))
            {
                File.Delete(archivedPath);
            }
            File.Move(sourcePath, archivedPath);

            Console.WriteLine("Conversion succeeded. Original file archived to: " + archivedPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}