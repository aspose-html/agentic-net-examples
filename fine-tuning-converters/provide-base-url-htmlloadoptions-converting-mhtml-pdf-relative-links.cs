// Provide a base URL in HtmlLoadOptions when converting MHTML to ensure relative links resolve correctly in the PDF.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input MHTML file and output PDF file paths
            string sourcePath = "sample.mht";
            string outputPath = "result.pdf";

            // Ensure a minimal MHTML file exists
            if (!File.Exists(sourcePath))
            {
                string minimalMhtml = @"From: <Saved by WebKit>
Subject: Sample
Date: Thu, 1 Jan 1970 00:00:00 GMT
MIME-Version: 1.0
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""; type=""text/html""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""
Content-Transfer-Encoding: quoted-printable

<html>
<head><title>Test</title></head>
<body>
<p>Hello, world!</p>
<img src=""images/pic.png"" />
</body>
</html>

------=_NextPart_000_0000--
";
                File.WriteAllText(sourcePath, minimalMhtml);
            }

            // Base URL to resolve relative links (e.g., the image in the MHTML)
            string baseUrl = "https://example.com/";

            // Open the MHTML file as a stream
            using (FileStream stream = File.OpenRead(sourcePath))
            {
                // Load the document with the specified base URL
                HTMLDocument document = new HTMLDocument(stream, baseUrl);

                // Set PDF save options (default options are sufficient)
                PdfSaveOptions pdfOptions = new PdfSaveOptions();

                // Convert the loaded document to PDF
                Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPath);
            }

            Console.WriteLine($"Conversion completed successfully. PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}