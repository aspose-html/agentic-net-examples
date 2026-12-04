// Render an EPUB to DOCX while setting DocRenderingOptions.PageSize to custom 8.5 by 13 inches.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output locations
            string dataDir = "Data";
            string outputDir = "Output";
            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(outputDir);

            // Path to the source EPUB file (ensure this file exists)
            string sourcePath = Path.Combine(dataDir, "sample.epub");
            // Path for the resulting DOCX file
            string savePath = Path.Combine(outputDir, "output.docx");

            // Open the EPUB file as a stream
            using (Stream stream = File.OpenRead(sourcePath))
            {
                // Configure DOC rendering options with custom page size (8.5" x 13")
                Aspose.Html.Rendering.Doc.DocRenderingOptions options = new Aspose.Html.Rendering.Doc.DocRenderingOptions();
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(
                        Aspose.Html.Drawing.Length.FromInches(8.5),
                        Aspose.Html.Drawing.Length.FromInches(13)));

                // Create a DOC device for output
                using (Aspose.Html.Rendering.Doc.DocDevice device = new Aspose.Html.Rendering.Doc.DocDevice(options, savePath))
                {
                    // Render the EPUB to DOCX
                    using (Aspose.Html.Rendering.EpubRenderer renderer = new Aspose.Html.Rendering.EpubRenderer())
                    {
                        renderer.Render(device, stream);
                    }
                }
            }

            Console.WriteLine("EPUB successfully converted to DOCX at:");
            Console.WriteLine(savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}