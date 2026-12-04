// Render an MHTML file to XPS with AdjustToWidestPage true to ensure optimal page fitting.

using System;
using System.IO;
using System.Drawing;

namespace AsposeHtmlMhtmlToXps
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Define input MHTML file path and output XPS file path
                string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "input.mhtml");
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.xps");

                // Open the MHTML file as a read stream
                using (FileStream stream = File.OpenRead(inputPath))
                {
                    // Configure XPS save options
                    Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                    options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                        new Aspose.Html.Drawing.Size(
                            Aspose.Html.Drawing.Length.FromInches(8.3f),
                            Aspose.Html.Drawing.Length.FromInches(5.8f)
                        )
                    );
                    options.PageSetup.AdjustToWidestPage = true;
                    options.BackgroundColor = Color.LightGray; // System.Drawing.Color

                    // Perform the conversion
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                }

                Console.WriteLine($"Conversion completed. XPS saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during conversion: {ex.Message}");
            }
        }
    }
}