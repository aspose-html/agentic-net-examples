// Create PdfSaveOptions, set DocumentInfo title and author, and convert book.html to MetadataPdf.pdf.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "book.html";
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath,
                    "<!DOCTYPE html><html><head><title>Book</title></head><body><h1>Sample Book</h1><p>This is a sample book content.</p></body></html>");
            }

            string savePath = "MetadataPdf.pdf";

            var document = new Aspose.Html.HTMLDocument(sourcePath);
            var options = new Aspose.Html.Saving.PdfSaveOptions();

            options.DocumentInfo.Title = "Sample Book";
            options.DocumentInfo.Author = "John Doe";

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("PDF conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}