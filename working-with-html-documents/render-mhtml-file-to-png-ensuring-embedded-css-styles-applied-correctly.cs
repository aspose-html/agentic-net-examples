// Render an MHTML file to PNG, ensuring embedded CSS styles are applied correctly.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.mhtml";
                string outputPath = "output.png";

                if (!System.IO.File.Exists(inputPath))
                {
                    string mhtmlContent = "From: <saved by Aspose.HTML>\r\n" +
                                          "Subject: Sample MHTML\r\n" +
                                          "MIME-Version: 1.0\r\n" +
                                          "Content-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n" +
                                          "------=_NextPart_000_0000\r\n" +
                                          "Content-Type: text/html; charset=\"utf-8\"\r\n" +
                                          "Content-Transfer-Encoding: quoted-printable\r\n\r\n" +
                                          "<!DOCTYPE html><html><head><style>body{background-color:#ffcc00;}</style></head><body><h1>Hello MHTML</h1></body></html>\r\n" +
                                          "------=_NextPart_000_0000--";
                    System.IO.File.WriteAllText(inputPath, mhtmlContent);
                }

                using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
                {
                    Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
                    options.UseAntialiasing = true;
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                }

                System.Console.WriteLine("Conversion completed. Output saved to " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}