// Convert MHTML to DOCX with PageSetup Letter, 1 cm margins, embed all fonts, Css.MediaType set to Print, then save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input MHTML file path
            string inputPath = "sample.mhtml";
            // Output DOCX file path
            string outputPath = "output.docx";

            // Ensure sample input exists (create a minimal MHTML if not)
            if (!File.Exists(inputPath))
            {
                // Create a simple MHTML file with basic HTML content
                string mhtmlContent = "From: <Saved by Aspose.HTML>\r\n" +
                                      "Subject: Sample MHTML\r\n" +
                                      "Content-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n" +
                                      "------=_NextPart_000_0000\r\n" +
                                      "Content-Type: text/html; charset=\"utf-8\"\r\n\r\n" +
                                      "<html><head><title>Sample</title></head><body><p>Hello, World!</p></body></html>\r\n" +
                                      "------=_NextPart_000_0000--";
                File.WriteAllText(inputPath, mhtmlContent);
            }

            // Open MHTML file stream
            System.IO.Stream stream = System.IO.File.OpenRead(inputPath);

            // Configure DOCX save options
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

            // Set page size to Letter (8.5 x 11 inches)
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Length.FromInches(8.5),
                Aspose.Html.Drawing.Length.FromInches(11));

            // Set 1 cm margins on all sides
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Length.FromCentimeters(1));

            // Create page with size and margin
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, margin);
            options.PageSetup.AnyPage = page;

            // Embed all fonts
            options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;

            // Set CSS media type to Print
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

            // Perform conversion
            Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}