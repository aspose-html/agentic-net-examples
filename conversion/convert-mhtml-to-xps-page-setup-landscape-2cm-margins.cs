// Convert MHTML to XPS with PageSetup landscape orientation and 2 cm margins, then save.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.mhtml";
            string outputPath = "output.xps";

            using (Stream stream = File.OpenRead(inputPath))
            {
                XpsSaveOptions options = new XpsSaveOptions();
                options.BackgroundColor = System.Drawing.Color.White;

                Size pageSize = new Size(
                    Length.FromInches(8.3f),
                    Length.FromInches(5.8f));

                Page page = new Page(pageSize);
                page.Margin = new Margin(Length.FromCentimeters(2));

                options.PageSetup.AnyPage = page;

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}