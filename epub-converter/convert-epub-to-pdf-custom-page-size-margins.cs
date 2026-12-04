// Convert an EPUB file to PDF with custom page size and margins.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "output.pdf";

            if (!File.Exists(inputPath))
            {
                // Create a placeholder EPUB file (empty content)
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.PdfSaveOptions();

                var pageSize = new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromPixels(595),
                    Aspose.Html.Drawing.Length.FromPixels(842));

                var margin = new Aspose.Html.Drawing.Margin(
                    Aspose.Html.Drawing.Length.FromPixels(50),
                    Aspose.Html.Drawing.Length.FromPixels(50),
                    Aspose.Html.Drawing.Length.FromPixels(50),
                    Aspose.Html.Drawing.Length.FromPixels(50));

                var anyPage = new Aspose.Html.Drawing.Page(pageSize, margin);
                options.PageSetup.AnyPage = anyPage;

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB conversion completed successfully. Output saved to: " + Path.GetFullPath("output.pdf"));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}