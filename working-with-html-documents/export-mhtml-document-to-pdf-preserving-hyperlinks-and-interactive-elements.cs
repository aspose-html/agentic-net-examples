// Export an MHTML document to PDF while preserving hyperlinks and interactive elements.

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string sourcePath = "sample.mhtml";
            string outputPath = "output.pdf";

            // Create a minimal MHTML file if it does not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                string mhtmlContent = "From: <saved by Aspose.HTML>\r\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_0000_01D4C0A0.12345678\"\r\n\r\n------=_NextPart_000_0000_01D4C0A0.12345678\r\nContent-Type: text/html; charset=\"utf-8\"\r\n\r\n<html><body><a href=\"https://example.com\">Example Link</a></body></html>\r\n------=_NextPart_000_0000_01D4C0A0.12345678--";
                System.IO.File.WriteAllText(sourcePath, mhtmlContent);
            }

            using (System.IO.Stream stream = System.IO.File.OpenRead(sourcePath))
            {
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            System.Console.WriteLine("MHTML has been successfully converted to PDF: " + outputPath);
            System.Console.WriteLine("Note: Extracting text from the PDF requires a separate validated PDF parsing library.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}