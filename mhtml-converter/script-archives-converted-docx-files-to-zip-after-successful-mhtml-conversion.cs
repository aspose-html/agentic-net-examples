// Write a script that archives converted DOCX files to a zip archive after successful MHTML conversion.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string mhtmlPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.mhtml");
            string docxPath = Path.Combine(Directory.GetCurrentDirectory(), "converted.docx");
            string zipPath = Path.Combine(Directory.GetCurrentDirectory(), "converted_docs.zip");

            // Ensure a sample MHTML file exists
            if (!File.Exists(mhtmlPath))
            {
                string sampleMhtmlContent = "From: <test@example.com>\r\nSubject: Sample\r\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n------=_NextPart_000_0000\r\nContent-Type: text/html; charset=\"utf-8\"\r\n\r\n<html><body><p>Sample MHTML content.</p></body></html>\r\n------=_NextPart_000_0000--";
                File.WriteAllText(mhtmlPath, sampleMhtmlContent);
            }

            // Open MHTML stream
            using (FileStream inputStream = File.OpenRead(mhtmlPath))
            {
                // Set DOCX save options
                DocSaveOptions options = new DocSaveOptions();

                // Convert MHTML to DOCX
                Aspose.Html.Converters.Converter.ConvertMHTML(inputStream, options, docxPath);
            }

            // Verify conversion succeeded
            if (!File.Exists(docxPath))
            {
                Console.WriteLine("Conversion failed: DOCX file not created.");
                return;
            }

            // Create ZIP archive and add the converted DOCX
            using (FileStream zipStream = new FileStream(zipPath, FileMode.Create))
            using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Create, true))
            {
                archive.CreateEntryFromFile(docxPath, Path.GetFileName(docxPath));
            }

            Console.WriteLine("Conversion and archiving completed successfully.");
            Console.WriteLine($"DOCX: {docxPath}");
            Console.WriteLine($"ZIP : {zipPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}