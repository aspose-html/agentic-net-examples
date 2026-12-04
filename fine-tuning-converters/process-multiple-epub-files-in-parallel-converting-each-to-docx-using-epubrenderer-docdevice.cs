// Process multiple EPUB files in parallel, converting each to DOCX using EpubRenderer and DocDevice.

using System;
using System.IO;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        try
        {
            string inputDir = "InputEpubs";
            string outputDir = "OutputDocx";

            Directory.CreateDirectory(inputDir);
            Directory.CreateDirectory(outputDir);

            // Example: create a minimal dummy EPUB file if none exist
            string[] existingEpubs = Directory.GetFiles(inputDir, "*.epub");
            if (existingEpubs.Length == 0)
            {
                string dummyEpubPath = Path.Combine(inputDir, "sample.epub");
                using (FileStream fs = new FileStream(dummyEpubPath, FileMode.Create, FileAccess.Write))
                {
                    // Write minimal EPUB header (just for demonstration; real EPUB needed for actual conversion)
                    byte[] header = System.Text.Encoding.UTF8.GetBytes("Dummy EPUB content");
                    fs.Write(header, 0, header.Length);
                }
            }

            string[] epubFiles = Directory.GetFiles(inputDir, "*.epub");

            Parallel.ForEach(epubFiles, epubPath =>
            {
                try
                {
                    using (Stream stream = File.OpenRead(epubPath))
                    {
                        string outputPath = Path.Combine(outputDir,
                            Path.GetFileNameWithoutExtension(epubPath) + ".docx");

                        var renderer = new Aspose.Html.Rendering.EpubRenderer();

                        var options = new Aspose.Html.Rendering.Doc.DocRenderingOptions();
                        // Set a default page size (e.g., A4: 595x842 points)
                        options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                            new Aspose.Html.Drawing.Size(595, 842));

                        using (var device = new Aspose.Html.Rendering.Doc.DocDevice(options, outputPath))
                        {
                            renderer.Render(device, stream);
                        }
                    }

                    Console.WriteLine($"Converted '{epubPath}' to DOCX successfully.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing '{epubPath}': {ex.Message}");
                }
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fatal error: {ex.Message}");
        }
    }
}