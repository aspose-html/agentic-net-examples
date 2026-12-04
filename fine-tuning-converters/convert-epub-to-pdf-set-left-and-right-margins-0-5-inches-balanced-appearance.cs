// Convert an EPUB to PDF and set both left and right margins to 0.5 inches for balanced appearance.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputFile = "sample.epub";
            string outputDir = "output";
            System.IO.Directory.CreateDirectory(outputDir);
            string outputPath = System.IO.Path.Combine(outputDir, "result.pdf");

            if (!System.IO.File.Exists(inputFile))
            {
                System.IO.File.WriteAllBytes(inputFile, new byte[0]);
            }

            using (System.IO.FileStream stream = System.IO.File.OpenRead(inputFile))
            {
                var options = new Aspose.Html.Saving.PdfSaveOptions();
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(
                        Aspose.Html.Drawing.Length.FromInches(8.5),
                        Aspose.Html.Drawing.Length.FromInches(11)),
                    new Aspose.Html.Drawing.Margin(
                        Aspose.Html.Drawing.Length.FromInches(0.5),
                        Aspose.Html.Drawing.Length.FromInches(0),
                        Aspose.Html.Drawing.Length.FromInches(0.5),
                        Aspose.Html.Drawing.Length.FromInches(0))
                );

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            System.Console.WriteLine("EPUB converted to PDF successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}