// Convert MHTML to XPS with PageSetup orientation portrait, margins 2 cm, and BackgroundColor black, then save.

using System;
using System.IO;
using System.Drawing;

namespace ConvertMhtmlToXps
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.mhtml";
                string outputPath = "output.xps";

                if (!File.Exists(inputPath))
                {
                    File.WriteAllText(inputPath, "<html><body><h1>Hello MHTML</h1></body></html>");
                }

                using (Stream stream = File.OpenRead(inputPath))
                {
                    Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                    options.BackgroundColor = System.Drawing.Color.Black;
                    options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                        new Aspose.Html.Drawing.Size(
                            Aspose.Html.Drawing.Length.FromInches(8.3f),
                            Aspose.Html.Drawing.Length.FromInches(5.8f)
                        ),
                        new Aspose.Html.Drawing.Margin(
                            Aspose.Html.Drawing.Length.FromCentimeters(2),
                            Aspose.Html.Drawing.Length.FromCentimeters(2),
                            Aspose.Html.Drawing.Length.FromCentimeters(2),
                            Aspose.Html.Drawing.Length.FromCentimeters(2)
                        )
                    );

                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                }

                Console.WriteLine("Conversion completed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}