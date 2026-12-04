// Using supplied local HTML, use Converter.ConvertMHTML with a FileStream and XpsSaveOptions to produce an XPS file named mhtmlOutput.xps.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Path to the input MHTML file (create a minimal placeholder if it doesn't exist)
            string htmlPath = "sample.mhtml";
            if (!File.Exists(htmlPath))
            {
                // Create a simple MHTML-like file (for demonstration purposes)
                File.WriteAllText(htmlPath, @"From: <Saved by WebKit>
Subject: Sample MHTML
Date: Thu, 1 Jan 1970 00:00:00 GMT
MIME-Version: 1.0
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""
Content-Transfer-Encoding: quoted-printable

<html><body><h1>Hello, MHTML!</h1></body></html>

------=_NextPart_000_0000--");
            }

            // Configure XPS save options
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();

            // Convert MHTML to XPS using a FileStream
            using (FileStream stream = new FileStream(htmlPath, FileMode.Open, FileAccess.Read))
            {
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, "mhtmlOutput.xps");
            }

            Console.WriteLine("Conversion completed successfully. Output: mhtmlOutput.xps");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}