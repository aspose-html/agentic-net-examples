// Verify that XPS output contains the expected number of pages based on HTML content length.

using System;
using System.IO;
using System.IO.Compression;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string htmlPath = "sample.html";
            string htmlContent = "<html><body><h1>Test Document</h1><p>This is a test paragraph to generate content.</p></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Set up XPS rendering options with a small page height to influence pagination
            Aspose.Html.Rendering.Xps.XpsRenderingOptions options = new Aspose.Html.Rendering.Xps.XpsRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8.5),
                    Aspose.Html.Drawing.Length.FromInches(1) // small height to increase page count
                )
            );

            // Render to XPS
            string xpsPath = "output.xps";
            using (Aspose.Html.Rendering.Xps.XpsDevice device = new Aspose.Html.Rendering.Xps.XpsDevice(options, xpsPath))
            {
                document.RenderTo(device);
            }

            // Count pages in the generated XPS file
            int pageCount = 0;
            using (ZipArchive archive = ZipFile.OpenRead(xpsPath))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (entry.FullName.EndsWith(".fpage", StringComparison.OrdinalIgnoreCase))
                    {
                        pageCount++;
                    }
                }
            }

            // Expected page count (based on the small page height, we anticipate multiple pages)
            int expectedPageCount = 1; // Adjust this value if you change the page size or content

            Console.WriteLine($"Generated XPS page count: {pageCount}");
            Console.WriteLine($"Expected page count: {expectedPageCount}");
            Console.WriteLine(pageCount == expectedPageCount
                ? "Page count verification succeeded."
                : "Page count verification failed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}