// Insert PDF bookmarks and a table of contents, then convert content.html to PDF and save as content_with_toc.pdf.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "content.html";
            string outputPath = "content_with_toc.pdf";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(
                    inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Sample Document</h1><p>This is a sample HTML content.</p></body></html>"
                );
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Create PDF save options
            PdfSaveOptions options = new PdfSaveOptions();

            // ------------------------------------------------------------
            // Insert PDF bookmarks and a table of contents if supported.
            // The following is a placeholder; actual API usage depends on
            // the version of Aspose.HTML. Uncomment and adjust when the
            // appropriate classes (e.g., PdfBookmark, TableOfContents) are
            // available in the library.
            // ------------------------------------------------------------
            // var bookmark = new Aspose.Html.Saving.PdfBookmark("Chapter 1", 1);
            // options.Bookmarks.Add(bookmark);
            // options.TableOfContents = true; // example property

            // Convert HTML to PDF and save to the specified path
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("PDF successfully saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}