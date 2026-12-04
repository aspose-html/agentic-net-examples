// Write code to convert MHTML to XPS and then extract the XPS package contents for analysis.

using System;
using System.IO;
using System.IO.Compression;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string mhtmlPath = "sample.mht";
            string xpsPath = "output.xps";

            // Create a minimal MHTML file if it does not exist
            if (!File.Exists(mhtmlPath))
            {
                string mhtmlContent = 
@"From: <Saved by WebKit>
Subject: 
Date: 
MIME-Version: 1.0
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""
Content-Transfer-Encoding: quoted-printable

<html><body><h1>Hello MHTML</h1></body></html>
------=_NextPart_000_0000--";
                File.WriteAllText(mhtmlPath, mhtmlContent);
            }

            // Convert MHTML to XPS
            using (FileStream mhtmlStream = File.OpenRead(mhtmlPath))
            {
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                Aspose.Html.Converters.Converter.ConvertMHTML(mhtmlStream, options, xpsPath);
            }

            Console.WriteLine($"MHTML converted to XPS: {xpsPath}");

            // Extract XPS package contents (XPS is a ZIP archive)
            using (FileStream xpsFileStream = File.OpenRead(xpsPath))
            using (ZipArchive zip = new ZipArchive(xpsFileStream, ZipArchiveMode.Read))
            {
                Console.WriteLine("XPS package contents:");
                foreach (ZipArchiveEntry entry in zip.Entries)
                {
                    Console.WriteLine($"- {entry.FullName}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}