// Using supplied local HTML, insert PDF bookmarks, then convert document to PDF preserving bookmarks, saving as pdf_with_bookmarks.pdf.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "pdf_with_bookmarks.pdf";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Original content.</p></body></html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Load the HTML document from the file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a heading element that will act as a PDF bookmark
            Aspose.Html.HTMLElement heading = (Aspose.Html.HTMLElement)document.CreateElement("h1");
            heading.SetAttribute("id", "section1");
            heading.TextContent = "Section 1";

            // Insert the heading at the beginning of the body
            Aspose.Html.Dom.Node firstChild = document.Body.FirstChild;
            if (firstChild != null)
            {
                document.Body.InsertBefore(heading, firstChild);
            }
            else
            {
                document.Body.AppendChild(heading);
            }

            // Convert the modified HTML document to PDF, preserving bookmarks
            Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPath);

            Console.WriteLine("PDF conversion completed successfully. Output file: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}