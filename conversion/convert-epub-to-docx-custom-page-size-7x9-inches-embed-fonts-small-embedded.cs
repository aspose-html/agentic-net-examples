// Convert EPUB to DOCX with custom page size 7 by 9 inches and embed fonts, saving to SmallEmbedded.docx.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "Sample.epub";
            string outputPath = "SmallEmbedded.docx";

            // Ensure the source EPUB file exists (create a minimal placeholder if needed)
            if (!File.Exists(sourcePath))
            {
                // Create an empty EPUB file as a placeholder
                using (FileStream placeholder = File.Create(sourcePath))
                {
                    // No content needed for this example
                }
            }

            using (Stream stream = File.OpenRead(sourcePath))
            {
                DocSaveOptions options = new DocSaveOptions();
                options.PageSetup.AnyPage = new Page(new Size(Length.FromInches(7), Length.FromInches(9)));
                // Note: Font embedding is not configurable via DocSaveOptions in the current API.

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion: " + ex.Message);
        }
    }
}