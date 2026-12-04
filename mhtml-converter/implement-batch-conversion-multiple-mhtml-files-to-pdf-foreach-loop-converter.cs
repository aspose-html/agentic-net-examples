// Implement batch conversion of multiple MHTML files to PDF using a foreach loop and Converter.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string folderPath = "MhtmlFiles";

            if (!System.IO.Directory.Exists(folderPath))
            {
                System.IO.Directory.CreateDirectory(folderPath);
                // Create a minimal sample MHTML file
                string samplePath = System.IO.Path.Combine(folderPath, "sample.mhtml");
                System.IO.File.WriteAllText(samplePath, string.Empty);
            }

            ConvertMhtmlFilesInFolder(folderPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }

    static void ConvertMhtmlFilesInFolder(string folderPath)
    {
        string[] mhtmlFiles = System.IO.Directory.GetFiles(folderPath, "*.mhtml");
        foreach (string mhtmlPath in mhtmlFiles)
        {
            using (System.IO.FileStream stream = System.IO.File.OpenRead(mhtmlPath))
            {
                var options = new Aspose.Html.Saving.PdfSaveOptions();
                string outputPath = System.IO.Path.ChangeExtension(mhtmlPath, ".pdf");
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                System.Console.WriteLine($"Converted: {System.IO.Path.GetFileName(mhtmlPath)} -> {System.IO.Path.GetFileName(outputPath)}");
            }
        }
    }
}