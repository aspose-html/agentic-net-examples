// Convert HTML from a ZIP archive to JPG using ZipArchiveMessageHandler with custom DPI option.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string zipPath = "input.zip";
            string extractDir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "HTMLFromZip");
            System.IO.Directory.CreateDirectory(extractDir);

            // Extract HTML files from the ZIP archive
            using (System.IO.FileStream zipStream = System.IO.File.OpenRead(zipPath))
            using (System.IO.Compression.ZipArchive archive = new System.IO.Compression.ZipArchive(zipStream, System.IO.Compression.ZipArchiveMode.Read))
            {
                foreach (System.IO.Compression.ZipArchiveEntry entry in archive.Entries)
                {
                    if (entry.FullName.EndsWith(".html", System.StringComparison.OrdinalIgnoreCase))
                    {
                        string entryPath = System.IO.Path.Combine(extractDir, entry.FullName);
                        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(entryPath));

                        using (System.IO.Stream entryStream = entry.Open())
                        using (System.IO.Stream fileStream = System.IO.File.Create(entryPath))
                        {
                            entryStream.CopyTo(fileStream);
                        }
                    }
                }
            }

            // Locate the extracted HTML file
            string htmlPath = System.IO.Directory.GetFiles(extractDir, "*.html", System.IO.SearchOption.AllDirectories)[0];
            string outputPath = "output.jpg";

            // Configure image conversion options with custom DPI
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.HorizontalResolution = 300; // DPI X
            options.VerticalResolution = 300;   // DPI Y

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Convert HTML to JPEG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}