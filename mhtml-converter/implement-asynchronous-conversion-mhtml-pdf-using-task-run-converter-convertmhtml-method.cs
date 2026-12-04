// Implement asynchronous conversion of MHTML to PDF using Task.Run and Converter.ConvertMHTML method.

using System;
using System.IO;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        try
        {
            string folderPath = "MhtmlSamples";
            Directory.CreateDirectory(folderPath);

            // Create a minimal MHTML sample if none exist
            string sampleFile = Path.Combine(folderPath, "sample.mhtml");
            if (!File.Exists(sampleFile))
            {
                string mhtmlContent = 
@"From: <Saved by Aspose>
Subject: Sample
MIME-Version: 1.0
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""

<html><body><h1>Hello MHTML</h1></body></html>
------=_NextPart_000_0000--";
                File.WriteAllText(sampleFile, mhtmlContent);
            }

            await ConvertMhtmlFilesInFolderAsync(folderPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static async Task ConvertMhtmlFilesInFolderAsync(string folderPath)
    {
        string[] mhtmlFiles = Directory.GetFiles(folderPath, "*.mhtml");
        foreach (string mhtmlPath in mhtmlFiles)
        {
            await Task.Run(() =>
            {
                using (FileStream stream = File.OpenRead(mhtmlPath))
                {
                    var options = new Aspose.Html.Saving.PdfSaveOptions();
                    string pdfPath = Path.ChangeExtension(mhtmlPath, ".pdf");
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, pdfPath);
                    Console.WriteLine($"Converted: {Path.GetFileName(pdfPath)}");
                }
            });
        }
    }
}