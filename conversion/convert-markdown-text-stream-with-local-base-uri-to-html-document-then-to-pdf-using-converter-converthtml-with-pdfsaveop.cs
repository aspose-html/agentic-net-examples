// Convert a supplied Markdown text stream with a local base URI to an HTMLDocument, then to PDF using Converter.ConvertHTML with PdfSaveOptions through an intermediate HTMLDocument.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string markdown = "# Sample Title\n\nThis is a **markdown** document.";
            string baseUri = "about:blank";

            byte[] markdownBytes = System.Text.Encoding.UTF8.GetBytes(markdown);
            using (System.IO.MemoryStream markdownStream = new System.IO.MemoryStream(markdownBytes))
            {
                Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, baseUri);
                Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
                string outputPdf = "output.pdf";
                Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, pdfOptions, outputPdf);
                Console.WriteLine("PDF saved to " + System.IO.Path.GetFullPath(outputPdf));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}