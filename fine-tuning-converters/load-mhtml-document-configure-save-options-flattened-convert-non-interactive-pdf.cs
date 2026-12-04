// Load an MHTML document, configure PdfSaveOptions to Flattened, and convert it to a non‑interactive PDF.

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "input.mhtml";
            string resultPath = "output.pdf";

            if (!System.IO.File.Exists(sourcePath))
            {
                string mhtmlContent = "From: <saved by Aspose>\r\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_0000_01D6C0E0.12345678\"\r\n\r\n------=_NextPart_000_0000_01D6C0E0.12345678\r\nContent-Type: text/html; charset=\"utf-8\"\r\n\r\n<html><body><h1>Sample MHTML</h1></body></html>\r\n------=_NextPart_000_0000_01D6C0E0.12345678--";
                System.IO.File.WriteAllText(sourcePath, mhtmlContent);
            }

            var options = new Aspose.Html.Saving.PdfSaveOptions
            {
                FormFieldBehaviour = Aspose.Html.Rendering.Pdf.FormFieldBehaviour.Flattened
            };

            Aspose.Html.Converters.Converter.ConvertMHTML(sourcePath, options, resultPath);

            System.Console.WriteLine("Conversion completed. PDF saved to: " + resultPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}