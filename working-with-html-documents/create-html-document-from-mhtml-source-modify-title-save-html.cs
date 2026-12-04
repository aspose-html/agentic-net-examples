// Create an HTML document from an MHTML source, modify its title, and save as HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.mhtml";
            string outputPath = "output.html";

            // Create a minimal MHTML file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string mhtmlContent =
@"From: <Saved by Aspose.Html>
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""
Content-Location: file:///C:/temp/sample.html

<html><head><title>Original Title</title></head><body>Hello, MHTML!</body></html>
------=_NextPart_000_0000--";

                File.WriteAllText(sourcePath, mhtmlContent);
            }

            // Load the MHTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath))
            {
                // Modify the title
                document.Title = "Modified Title";

                // Save as regular HTML
                document.Save(outputPath, Aspose.Html.Saving.HTMLSaveFormat.Original);
            }

            Console.WriteLine($"MHTML file '{sourcePath}' was converted to HTML with updated title at '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}