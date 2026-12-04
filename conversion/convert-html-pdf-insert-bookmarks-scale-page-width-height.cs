// Convert HTML to PDF after inserting PDF bookmarks and applying ScaleToPageWidth and ScaleToPageHeight flags, save as bookmarks_scaled.pdf.

using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            string savePath = "bookmarks_scaled.pdf";

            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body>" +
                    "<h1>Chapter 1</h1><p>Content of chapter 1.</p>" +
                    "<h2>Section 1.1</h2><p>Details of section 1.1.</p>" +
                    "<h1>Chapter 2</h1><p>Content of chapter 2.</p>" +
                    "</body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);

            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.PageSetup.PageLayoutOptions = Aspose.Html.Rendering.PageLayoutOptions.FitToContentWidth |
                                                  Aspose.Html.Rendering.PageLayoutOptions.FitToContentHeight;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("PDF successfully saved to: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}