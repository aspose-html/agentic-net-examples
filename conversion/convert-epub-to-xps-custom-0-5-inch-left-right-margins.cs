// Convert EPUB to XPS with custom margins of 0.5 inch left and right, saving to HalfInchMargins.xps.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path
            string inputPath = "sample.epub";

            // Ensure the input file exists (create an empty placeholder if necessary)
            if (!File.Exists(inputPath))
            {
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            // Open the EPUB file as a stream
            System.IO.Stream stream = System.IO.File.OpenRead(inputPath);

            // Configure XPS save options with custom margins (0.5 inch left and right)
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();

            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(816, 1056), // Approx. 8.5" x 11" at 96 DPI
                new Aspose.Html.Drawing.Margin(
                    Aspose.Html.Drawing.Length.FromInches(0.5), // left margin
                    Aspose.Html.Drawing.Length.FromInches(0),   // top margin
                    Aspose.Html.Drawing.Length.FromInches(0.5), // right margin
                    Aspose.Html.Drawing.Length.FromInches(0)    // bottom margin
                )
            );

            options.PageSetup.AnyPage = page;

            // Output XPS file path
            string outputPath = "HalfInchMargins.xps";

            // Perform the conversion
            Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);

            Console.WriteLine("EPUB successfully converted to XPS with half‑inch side margins.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}