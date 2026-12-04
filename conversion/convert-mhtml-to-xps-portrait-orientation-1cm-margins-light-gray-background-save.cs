// Convert MHTML to XPS with PageSetup portrait orientation, 1 cm margins, and light gray background, then save.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.xps";

            using (Stream stream = File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.XpsSaveOptions();
                options.BackgroundColor = Color.LightGray;

                var pageSize = new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8.3f),
                    Aspose.Html.Drawing.Length.FromInches(5.8f));

                var margin = new Aspose.Html.Drawing.Margin(
                    Aspose.Html.Drawing.Length.FromCentimeters(1),
                    Aspose.Html.Drawing.Length.FromCentimeters(1),
                    Aspose.Html.Drawing.Length.FromCentimeters(1),
                    Aspose.Html.Drawing.Length.FromCentimeters(1));

                var page = new Aspose.Html.Drawing.Page(pageSize, margin);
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