// Load an EPUB file, extract its first chapter as HTML, and save it to a local folder.

using System;
using System.IO;
using System.IO.Compression;
using System.Linq;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB path and output folder
            string epubPath = "sample.epub";
            string outputFolder = "output";

            // Ensure output directory exists
            Directory.CreateDirectory(outputFolder);

            // Create a minimal EPUB file with a single HTML chapter if it does not exist
            if (!File.Exists(epubPath))
            {
                using (ZipArchive zip = ZipFile.Open(epubPath, ZipArchiveMode.Create))
                {
                    ZipArchiveEntry entry = zip.CreateEntry("chapter1.xhtml");
                    using (StreamWriter writer = new StreamWriter(entry.Open()))
                    {
                        writer.Write("<html><body><h1>Chapter 1</h1><p>This is the first chapter.</p></body></html>");
                    }
                }
            }

            // Determine output file path
            string outputPath = Path.Combine(outputFolder, "chapter1.xhtml");

            // Open the EPUB archive for reading
            using (ZipArchive archive = ZipFile.OpenRead(epubPath))
            {
                // Find the first HTML/XHTML entry
                ZipArchiveEntry chapterEntry = archive.Entries.FirstOrDefault(e =>
                    e.FullName.EndsWith(".xhtml", StringComparison.OrdinalIgnoreCase) ||
                    e.FullName.EndsWith(".html", StringComparison.OrdinalIgnoreCase));

                if (chapterEntry == null)
                    throw new InvalidOperationException("No HTML/XHTML chapter was found in the EPUB archive.");

                // Extract the chapter to the output file
                using (Stream source = chapterEntry.Open())
                using (FileStream destination = File.Create(outputPath))
                {
                    source.CopyTo(destination);
                }
            }

            Console.WriteLine($"First chapter extracted to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}