// Create a unit test that ensures conversion to DOCX preserves paragraph spacing from the original MHTML.

using System;
using System.IO;
using System.IO.Compression;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample MHTML content with explicit paragraph spacing
            string mhtmlContent = @"From: <Saved by WebKit>
Subject: 
Date: Thu, 1 Jan 1970 00:00:00 GMT
MIME-Version: 1.0
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""; type=""text/html""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""
Content-Transfer-Encoding: quoted-printable

<html><body><p style=""margin-top:20px;"">First paragraph.</p><p style=""margin-top:20px;"">Second paragraph.</p></body></html>
------=_NextPart_000_0000--";

            string tempDir = Path.Combine(Path.GetTempPath(), "AsposeHtmlDocxTest");
            Directory.CreateDirectory(tempDir);

            string mhtmlPath = Path.Combine(tempDir, "sample.mht");
            File.WriteAllText(mhtmlPath, mhtmlContent, Encoding.UTF8);

            string docxPath = Path.Combine(tempDir, "output.docx");

            // Convert MHTML to DOCX
            using (Stream stream = File.OpenRead(mhtmlPath))
            {
                Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
                // Ensure DOCX format (default)
                options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, docxPath);
            }

            // Verify that paragraph spacing is preserved in the generated DOCX
            using (ZipArchive zip = ZipFile.OpenRead(docxPath))
            {
                ZipArchiveEntry entry = zip.GetEntry("word/document.xml");
                if (entry == null)
                    throw new Exception("DOCX does not contain word/document.xml.");

                string documentXml;
                using (Stream entryStream = entry.Open())
                using (StreamReader reader = new StreamReader(entryStream, Encoding.UTF8))
                {
                    documentXml = reader.ReadToEnd();
                }

                // Look for spacing definition (w:spacing) that corresponds to the original margin-top
                if (!documentXml.Contains("w:spacing"))
                    throw new Exception("Paragraph spacing information not found in DOCX XML.");

                // Simple check for 'w:before' attribute (twips conversion of 20px ≈ 400)
                if (!documentXml.Contains("w:before"))
                    throw new Exception("Expected spacing attribute (w:before) not present in DOCX XML.");
            }

            Console.WriteLine("Test Passed: Paragraph spacing preserved after MHTML to DOCX conversion.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}