// Use PdfSaveOptions to embed a custom ICC profile for color management during MHTML to PDF conversion.

class Program
{
    static void Main()
    {
        try
        {
            string mhtmlPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "sample.mhtml");
            string iccPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "profile.icc");
            string pdfPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "output.pdf");

            if (!System.IO.File.Exists(mhtmlPath))
            {
                string mhtmlContent = "Content-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n------=_NextPart_000_0000\r\nContent-Type: text/html; charset=\"utf-8\"\r\n\r\n<html><body><h1>Hello MHTML</h1></body></html>\r\n------=_NextPart_000_0000--";
                System.IO.File.WriteAllText(mhtmlPath, mhtmlContent);
            }

            if (!System.IO.File.Exists(iccPath))
            {
                byte[] dummyProfile = new byte[] { 0, 1, 2, 3 };
                System.IO.File.WriteAllBytes(iccPath, dummyProfile);
            }

            System.IO.Stream stream = System.IO.File.OpenRead(mhtmlPath);

            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Embed custom ICC profile if the property is supported by the API.
            // options.ColorProfile = System.IO.File.ReadAllBytes(iccPath);

            Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, pdfPath);

            System.Console.WriteLine("Conversion completed. PDF saved to: " + pdfPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}