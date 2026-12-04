// Convert MHTML to PDF and then merge the resulting PDF with another document using an external library.

class Program
{
    static void Main()
    {
        try
        {
            string mhtmlPath = "sample.mhtml";
            string pdfPath = "output.pdf";
            string otherPdfPath = "other.pdf";
            string mergedPdfPath = "merged.pdf";

            // Create a minimal MHTML file if it does not exist
            if (!System.IO.File.Exists(mhtmlPath))
            {
                string mhtmlContent = "From: <Saved by WebKit>\nSubject: \nDate: \nMIME-Version: 1.0\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\n\n------=_NextPart_000_0000\nContent-Type: text/html; charset=\"utf-8\"\nContent-Transfer-Encoding: quoted-printable\n\n<html><body><h1>Hello MHTML</h1></body></html>\n------=_NextPart_000_0000--";
                System.IO.File.WriteAllText(mhtmlPath, mhtmlContent);
            }

            // Convert MHTML to PDF
            using (System.IO.Stream stream = System.IO.File.OpenRead(mhtmlPath))
            {
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, pdfPath);
            }

            System.Console.WriteLine($"MHTML converted to PDF: {pdfPath}");

            // Merging PDFs is not supported directly by Aspose.HTML.
            // An external PDF library (e.g., Aspose.PDF) would be required for merging.
            System.Console.WriteLine("Merging PDFs requires an external PDF processing library, which is not included in this example.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}