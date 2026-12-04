// Convert MHTML to DOCX with PageSetup size A4 and 1 cm margins, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.mhtml";
            string outputPath = "output.docx";

            // Create a minimal MHTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string mhtmlContent = "From: <Saved by WebKit>\nSubject: \nDate: \nMIME-Version: 1.0\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\n\n------=_NextPart_000_0000\nContent-Type: text/html; charset=\"utf-8\"\nContent-Transfer-Encoding: quoted-printable\n\n<html><body><p>Hello MHTML</p></body></html>\n------=_NextPart_000_0000--";
                System.IO.File.WriteAllText(inputPath, mhtmlContent);
            }

            System.IO.Stream stream = System.IO.File.OpenRead(inputPath);

            var options = new Aspose.Html.Saving.DocSaveOptions();

            var width = Aspose.Html.Drawing.Length.FromCentimeters(21);
            var height = Aspose.Html.Drawing.Length.FromCentimeters(29.7);
            var size = new Aspose.Html.Drawing.Size(width, height);

            var marginLength = Aspose.Html.Drawing.Length.FromCentimeters(1);
            var margin = new Aspose.Html.Drawing.Margin(marginLength, marginLength, marginLength, marginLength);

            var page = new Aspose.Html.Drawing.Page(size, margin);
            options.PageSetup.AnyPage = page;

            Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}