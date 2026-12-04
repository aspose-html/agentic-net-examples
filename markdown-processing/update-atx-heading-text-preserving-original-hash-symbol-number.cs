// Update the text of an ATX heading while preserving its original number of hash symbols.

using System;
using System.IO;
using System.Security.Cryptography;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input MHTML file (minimal sample)
            string inputPath = "sample.mhtml";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><h1>Original Heading</h1><h2>Subheading</h2></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Open the source MHTML as a stream
            using (Stream inputStream = File.OpenRead(inputPath))
            {
                // Load HTML document from stream
                var document = new Aspose.Html.HTMLDocument(inputStream, "about:blank");

                // Update ATX headings (h1..h6) while preserving their level
                for (int level = 1; level <= 6; level++)
                {
                    var collection = document.GetElementsByTagName("h" + level);
                    for (int i = 0; i < collection.Length; i++)
                    {
                        var element = collection[i] as Aspose.Html.HTMLElement;
                        if (element != null)
                        {
                            element.InnerHTML = $"Updated Heading Level {level}";
                        }
                    }
                }

                // Define output DOCX path
                string outputPath = "output.docx";

                // Set DOCX save options
                var docOptions = new Aspose.Html.Saving.DocSaveOptions();
                docOptions.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

                // Convert HTML to DOCX
                Aspose.Html.Converters.Converter.ConvertHTML(document, docOptions, outputPath);
            }

            // Compute SHA-256 hash of the output file
            byte[] outputBytes = File.ReadAllBytes("output.docx");
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(outputBytes);
                string hashString = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                Console.WriteLine($"Output Path: output.docx");
                Console.WriteLine($"SHA-256: {hashString}");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}