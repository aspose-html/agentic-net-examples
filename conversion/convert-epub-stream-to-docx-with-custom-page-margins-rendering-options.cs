// Convert an EPUB stream to DOCX with custom page margins via rendering options.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB file and output DOCX file paths
            string inputPath = "sample.epub";
            string outputPath = "output.docx";

            // Ensure a sample EPUB file exists (create an empty placeholder if not)
            if (!File.Exists(inputPath))
            {
                using (FileStream fs = new FileStream(inputPath, FileMode.Create, FileAccess.Write))
                {
                    // Write minimal EPUB header bytes (just to have a file; real EPUB content is not required for this example)
                    byte[] placeholder = new byte[] { 0x50, 0x4B, 0x03, 0x04 }; // PK zip signature
                    fs.Write(placeholder, 0, placeholder.Length);
                }
            }

            // Open the EPUB file as a stream
            using (Stream stream = File.OpenRead(inputPath))
            {
                // Configure DOCX save options with custom page size and margins
                Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

                // Page size: 8.5 x 11 inches (standard Letter)
                // Margins: 1 inch on all sides
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(
                        Aspose.Html.Drawing.Length.FromInches(8.5),
                        Aspose.Html.Drawing.Length.FromInches(11)),
                    new Aspose.Html.Drawing.Margin(
                        Aspose.Html.Drawing.Length.FromInches(1), // left
                        Aspose.Html.Drawing.Length.FromInches(1), // top
                        Aspose.Html.Drawing.Length.FromInches(1), // right
                        Aspose.Html.Drawing.Length.FromInches(1)  // bottom
                    )
                );

                // Perform the conversion from EPUB stream to DOCX file
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB has been successfully converted to DOCX with custom margins.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion: " + ex.Message);
        }
    }
}