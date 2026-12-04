// Convert MHTML to JPEG image and write the output to a file path supplied by the user.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.jpg";

            if (!System.IO.File.Exists(inputPath))
            {
                string mhtmlContent = "From: <Saved by Aspose.HTML>\r\n" +
                                      "Subject: Sample MHTML\r\n" +
                                      "Date: Thu, 1 Jan 1970 00:00:00 GMT\r\n" +
                                      "MIME-Version: 1.0\r\n" +
                                      "Content-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n" +
                                      "------=_NextPart_000_0000\r\n" +
                                      "Content-Type: text/html; charset=\"utf-8\"\r\n" +
                                      "Content-Transfer-Encoding: quoted-printable\r\n\r\n" +
                                      "<html><body><h1>Hello MHTML</h1></body></html>\r\n" +
                                      "------=_NextPart_000_0000--";
                System.IO.File.WriteAllText(inputPath, mhtmlContent);
            }

            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}